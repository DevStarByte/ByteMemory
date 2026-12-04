// ByteMemory checks: every lesson and job can be solved with what the player has at that point, and the
// engine's memory (big built-in parts, live chips) behaves.
//
//   dotnet run --project Tests/Checks
//
// For each level it wires a reference solution (from the parts the player has unlocked by then, or the
// built-in part itself) and runs it through the game's own simulator and tests. Exit code 0 when
// everything passes.
using ByteMemory.Sim;

int fails = 0;
Level L(string id) => Library.Levels.First(l => l.Id == id);
void Expect(bool ok, string what) { Console.WriteLine($"  {what}: {(ok ? "PASS" : "FAIL")}"); if (!ok) fails++; }

// Board helper: named nodes, wires by (node, pin name).
CircuitData board = null; Level level = null; Dictionary<string, Node> parts = null;
void New(string id) => Use(L(id));
void Use(Level l) { level = l; board = Library.NewCircuit(level); foreach (var o in board.Nodes.Where(n => n.Type == "OUT")) o.X = 1180; parts = new(); }
int In(string name) => board.Nodes.First(n => n.Type == "IN" && level.Inputs[n.Index] == name).Id;
int Out(string name) => board.Nodes.First(n => n.Type == "OUT" && level.Outputs[n.Index] == name).Id;
void Part(string key, string type) { int k = parts.Count; parts[key] = board.Add(type, 264 + (k % 4) * 216, 24 + (k / 4) * 216); }
int OutPin(string type, string pin) => Array.IndexOf(Library.Chips[type].Outputs, pin);
int InPin(string type, string pin) => Array.IndexOf(Library.Chips[type].Inputs, pin);
// from: "IN:A0" or "key.PIN"; to: "OUT:S0" or "key.PIN"
void W(string from, string to)
{
    int fn, fp, tn, tp;
    if (from.StartsWith("IN:")) { fn = In(from[3..]); fp = 0; }
    else { var (k, p) = Split(from); fn = parts[k].Id; fp = OutPin(parts[k].Type, p); }
    if (to.StartsWith("OUT:")) { tn = Out(to[4..]); tp = 0; }
    else { var (k, p) = Split(to); tn = parts[k].Id; tp = InPin(parts[k].Type, p); }
    if (fp < 0 || tp < 0) throw new Exception($"bad pin {from} -> {to}");
    board.Wires.Add(new Wire { FromNode = fn, FromPin = fp, ToNode = tn, ToPin = tp });
}
(string, string) Split(string s) { int i = s.LastIndexOf('.'); return (s[..i], s[(i + 1)..]); }

// Runs the board through the level's tests the way the game does.
bool Passes()
{
    if (level.Sequence is { } seq)
    {
        var state = new MemoryState();
        for (int t = 0; t < seq.Ticks; t++)
        {
            var ev = new Evaluator(board, level, state);
            var got = ev.Run(seq.Inputs[t], evaluateAll: true);
            if (ev.HasCycle || !seq.Expected[t].AsSpan().SequenceEqual(got))
            {
                Console.WriteLine($"  tick {t}: want {string.Concat(seq.Expected[t].Select(b => b ? 1 : 0))} got {string.Concat(got.Select(b => b ? 1 : 0))}{(ev.HasCycle ? " (cycle)" : "")}");
                return false;
            }
            state = ev.NextState();
        }
        return true;
    }
    var e = new Evaluator(board, level);
    return level.TestRows().All(r => level.Spec(r).AsSpan().SequenceEqual(e.Run(r))) && !e.HasCycle;
}
void Check(string what) => Expect(Passes(), what);

// Only parts the player has at that point: the level's own available list.
void Fair(string what)
{
    var done = new HashSet<string>(Library.Levels.TakeWhile(l => l != level).Where(l => l.Kind == LevelKind.Lesson).Select(l => l.Id));
    done.UnionWith(level.Requires);
    var allowed = Library.Available(level, done);
    var used = board.Nodes.Where(n => !n.IsIO).Select(n => n.Type).Distinct().Where(t => !allowed.Contains(t)).ToList();
    Expect(used.Count == 0, $"{what} uses only parts it has{(used.Count > 0 ? " (not " + string.Join(", ", used) + ")" : "")}");
}

// A board holding just one part, wired pin for pin to the level's terminals.
void Single(string id, string type)
{
    New(id);
    Part("x", type);
    var spec = Library.Chips[type];
    for (int k = 0; k < level.Inputs.Length; k++) W("IN:" + level.Inputs[k], "x." + spec.Inputs[k]);
    for (int k = 0; k < level.Outputs.Length; k++) W("x." + spec.Outputs[k], "OUT:" + level.Outputs[k]);
}

Console.WriteLine("Engine");

// RAM16x4 on its own: write a few words, read them back.
{
    var ram = Library.Chips["RAM16x4"];
    long s = 0;
    bool[] In4(int a, int d, bool we) => [.. Evaluator.Row(a, 4), .. Evaluator.Row(d, 4), we];
    s = ram.Next(In4(3, 9, true), s);
    s = ram.Next(In4(15, 6, true), s);
    s = ram.Next(In4(3, 1, false), s);
    Expect(Bits.Get(ram.StateEval(In4(3, 0, false), s), 0, 4) == 9 && Bits.Get(ram.StateEval(In4(15, 0, false), s), 0, 4) == 6
        && Bits.Get(ram.StateEval(In4(0, 0, false), s), 0, 4) == 0, "RAM16x4 stores 16 words");
}

// Workshop chips with lots of memory become live chips and behave like their board.
{
    var gs = new SaveGame();
    // A chip around a RAM16x4: 64 bits, far beyond a table.
    var ws = Workshop.LevelFor("BIGRAM", ["A:4", "D:4", "WE"], ["Q:4"]);
    Use(ws); Part("r", "RAM16x4");
    W("IN:A", "r.A"); W("IN:D", "r.D"); W("IN:WE", "r.WE"); W("r.Q", "OUT:Q");
    Expect(Workshop.Save(gs, ws, board) is null, "a chip with a RAM16x4 saves");
    var big = gs.CustomChips[0];
    Expect(big.Live && big.Table.Length == 0 && big.StateBits == 0, "it is a live chip without a table");
    Expect(big.DirectInputs.SequenceEqual([0, 1, 2, 3]), $"its direct inputs are the address bits ({string.Join(",", big.DirectInputs)})");
    var json = System.Text.Json.JsonSerializer.Serialize(big);
    Expect(json.Contains("\"Live\":true") && !System.Text.Json.JsonSerializer.Serialize(new CustomChip()).Contains("Live"), "Live is saved, and left out for table chips");

    // One level up: a chip holding BIGRAM is live too.
    var outer = Workshop.LevelFor("RAMBOX", ["A:4", "D:4", "WE"], ["Q:4"]);
    Use(outer); Part("b", "BIGRAM");
    W("IN:A", "b.A"); W("IN:D", "b.D"); W("IN:WE", "b.WE"); W("b.Q", "OUT:Q");
    Expect(Workshop.Save(gs, outer, board) is null && gs.CustomChips[1].Live, "a chip holding a live chip is live");

    // Eight REGs in a row: 8 bits, more than a table may hold.
    var sh = Workshop.LevelFor("SHIFT8", ["IN"], ["Q"]);
    Use(sh);
    for (int b = 0; b < 8; b++) { Part("r" + b, "REG"); if (b > 0) W($"r{b - 1}.Q", $"r{b}.D"); }
    W("IN:IN", "r0.D"); W("r7.Q", "OUT:Q");
    Expect(Workshop.Save(gs, sh, board) is null && gs.CustomChips[2].Live && gs.CustomChips[2].DirectInputs.Length == 0, "8 REGs in a row make a live chip with no direct inputs");

    // On a clocked board: RAMBOX as a memory, and SHIFT8 as an 8-tick delay.
    string pattern = "1011001110001011010011100";
    var test = new Level
    {
        Id = "check:delay8", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "", Description = "", Inputs = ["IN"], Outputs = ["OUT"],
        Sequence = new SequenceTest(pattern.Select(c => new[] { c == '1' }).ToArray(),
            pattern.Select((c, t) => new[] { t >= 8 && pattern[t - 8] == '1' }).ToArray()),
    };
    Use(test); Part("s", "SHIFT8"); W("IN:IN", "s.IN"); W("s.Q", "OUT:OUT");
    Check("SHIFT8 delays by 8 ticks");

    // RAMBOX: write words at addresses, read them back later.
    int[] addr = [1, 2, 1, 7, 2, 7, 1, 0, 15, 15, 1];
    int[] data = [5, 9, 0, 3, 0, 0, 0, 0, 12, 0, 0];
    int[] we = [1, 1, 0, 1, 0, 0, 0, 0, 1, 0, 0];
    var mem = new int[16];
    var ins = new bool[addr.Length][];
    var exp = new bool[addr.Length][];
    for (int t = 0; t < addr.Length; t++)
    {
        ins[t] = [.. Evaluator.Row(addr[t], 4), .. Evaluator.Row(data[t], 4), we[t] == 1];
        exp[t] = Evaluator.Row(mem[addr[t]], 4);
        if (we[t] == 1) mem[addr[t]] = data[t];
    }
    var ramTest = new Level
    {
        Id = "check:ram", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "", Description = "",
        Inputs = ["A", "D", "WE"], InputWidths = [4, 4, 1], Outputs = ["Q"], OutputWidths = [4], Sequence = new SequenceTest(ins, exp),
    };
    Use(ramTest); Part("b", "RAMBOX");
    W("IN:A", "b.A"); W("IN:D", "b.D"); W("IN:WE", "b.WE"); W("b.Q", "OUT:Q");
    Check("RAMBOX (live chip in a live chip) reads and writes");

    // A loop through a live chip's memory is allowed: Q fed back into D is not a direct input.
    Use(ramTest); Part("b", "RAMBOX");
    W("IN:A", "b.A"); W("b.Q", "b.D"); W("IN:WE", "b.WE"); W("b.Q", "OUT:Q");
    var ev = new Evaluator(board, level);
    ev.Run(ins[0], evaluateAll: true);
    Expect(!ev.HasCycle, "a loop through a live chip's memory is not a signal loop");

    // Editing the inner chip rebuilds the outer one; small chips still get a table.
    var small = Workshop.LevelFor("TWO", ["D"], ["Q"]);
    Use(small); Part("a", "REG"); Part("b", "REG"); W("IN:D", "a.D"); W("a.Q", "b.D"); W("b.Q", "OUT:Q");
    Expect(Workshop.Save(gs, small, board) is null && !gs.CustomChips[3].Live && gs.CustomChips[3].StateBits == 2, "2 REGs still compile to a table");
}

// ROM contents.
Expect(Library.RomWord("3141592653589793", 2) == 4 && Library.RomWord("3F", 1) == 15 && Library.RomWord("12", 9) == 0 && Library.RomWord(null, 0) == 0, "ROM words read from hex");

Console.WriteLine("Lessons");

// Basics with the built-in parts.
foreach (var id in new[] { "half", "full", "add2", "eq3", "m-toggle", "m-hold", "m-count" })
{
    Single(id, L(id).Unlocks);
    Check($"{id} with the {level.Unlocks} part");
}

// REG as a NAND flip-flop (loops + CLK).
var bp = Blueprints.For(new SaveGame(), "REG");
level = bp.Level; board = bp.Board; Check("REG as a NAND flip-flop (loops + CLK)");

// ---------- Latches ----------
// SR latch: two NORs in a loop.
void SrLatch(string s, string r, string q)
{
    Part("nr", "NOR"); Part("ns", "NOR");
    W(r, "nr.A"); W("ns.Y", "nr.B"); W(s, "ns.A"); W("nr.Y", "ns.B"); W("nr.Y", q);
}
New("l-sr"); SrLatch("IN:S", "IN:R", "OUT:Q"); Check("SR latch from two NORs"); Fair("SR latch");

// D latch: SR latch set by D AND EN, reset by NOT D AND EN.
New("l-dlatch"); Part("nd", "NOT"); Part("set", "AND"); Part("rst", "AND");
W("IN:D", "nd.A"); W("IN:D", "set.A"); W("IN:EN", "set.B"); W("nd.Y", "rst.A"); W("IN:EN", "rst.B");
SrLatch("set.Y", "rst.Y", "OUT:Q"); Check("D latch from an SR latch"); Fair("D latch");

// Flip-flop: two D latches made of gates, the first open while CLK is 0, the second while it is 1.
New("l-flipflop"); Part("clk", "CLK"); Part("nclk", "NOT"); W("clk.CLK", "nclk.A");
void DLatch(string p, string d, string en, string q)
{
    Part(p + "nd", "NOT"); Part(p + "s", "AND"); Part(p + "r", "AND"); Part(p + "nr", "NOR"); Part(p + "ns", "NOR");
    W(d, p + "nd.A"); W(d, p + "s.A"); W(en, p + "s.B"); W(p + "nd.Y", p + "r.A"); W(en, p + "r.B");
    W(p + "r.Y", p + "nr.A"); W(p + "ns.Y", p + "nr.B"); W(p + "s.Y", p + "ns.A"); W(p + "nr.Y", p + "ns.B");
    if (q is not null) W(p + "nr.Y", q);
}
DLatch("m", "IN:D", "nclk.Y", null); DLatch("s", "mnr.Y", "clk.CLK", "OUT:Q");
Check("Flip-flop from two D latches"); Fair("Flip-flop");

// ---------- Memory ----------
New("m-toggle"); Part("r", "REG"); Part("x", "XOR"); W("r.Q", "x.A"); W("IN:T", "x.B"); W("x.Y", "r.D"); W("r.Q", "OUT:Q");
Check("TOGGLE from REG + XOR"); Fair("TOGGLE");
New("m-hold"); Part("r", "REG"); Part("m", "MUX"); W("IN:LOAD", "m.SEL"); W("r.Q", "m.A"); W("IN:D", "m.B"); W("m.OUT", "r.D"); W("r.Q", "OUT:Q");
Check("HOLD from REG + MUX"); Fair("HOLD");
New("m-count"); Part("r0", "REG"); Part("r1", "REG"); Part("h0", "HALF ADD"); Part("h1", "HALF ADD");
W("r0.Q", "h0.A"); W("IN:EN", "h0.B"); W("h0.SUM", "r0.D"); W("r1.Q", "h1.A"); W("h0.CARRY", "h1.B"); W("h1.SUM", "r1.D");
W("r0.Q", "OUT:Q0"); W("r1.Q", "OUT:Q1"); Check("COUNT2 from REGs + half adders"); Fair("COUNT2");

// ---------- Registers ----------
New("a-bus"); Part("s", "SPLIT4"); Part("j", "JOIN4");
W("IN:A", "s.IN"); W("s.B0", "j.B1"); W("s.B1", "j.B2"); W("s.B2", "j.B3"); W("s.B3", "OUT:C"); W("j.OUT", "OUT:D");
Check("Buses: doubling with SPLIT4/JOIN4"); Fair("Buses");
New("r-reg4"); Part("sd", "SPLIT4"); Part("j", "JOIN4");
W("IN:D", "sd.IN"); W("j.OUT", "OUT:Q");
for (int b = 0; b < 4; b++) { Part("h" + b, "HOLD"); W("sd.B" + b, $"h{b}.D"); W("IN:LOAD", $"h{b}.LOAD"); W($"h{b}.Q", "j.B" + b); }
Check("REG4 from HOLDs"); Fair("REG4");
New("u-mux4"); Part("sa", "SPLIT4"); Part("sb", "SPLIT4"); Part("j", "JOIN4");
W("IN:A", "sa.IN"); W("IN:B", "sb.IN"); W("j.OUT", "OUT:O");
for (int b = 0; b < 4; b++) { Part("m" + b, "MUX"); W("IN:SEL", $"m{b}.SEL"); W("sa.B" + b, $"m{b}.A"); W("sb.B" + b, $"m{b}.B"); W($"m{b}.OUT", "j.B" + b); }
Check("MUX4 from MUXes"); Fair("MUX4");
New("r-file"); Part("r0", "REG4"); Part("r1", "REG4"); Part("m", "MUX4"); Part("ns", "NOT"); Part("l0", "AND"); Part("l1", "AND");
W("IN:D", "r0.D"); W("IN:D", "r1.D"); W("IN:SEL", "ns.A"); W("ns.Y", "l0.A"); W("IN:WE", "l0.B"); W("IN:SEL", "l1.A"); W("IN:WE", "l1.B");
W("l0.Y", "r0.LOAD"); W("l1.Y", "r1.LOAD"); W("IN:SEL", "m.SEL"); W("r0.Q", "m.A"); W("r1.Q", "m.B"); W("m.O", "OUT:Q");
Check("Register file from 2 REG4s + MUX4"); Fair("Register file");
foreach (var (id, type) in new[] { ("r-reg4", "REG4"), ("u-mux4", "MUX4") }) { Single(id, type); Check($"{id} with the {type} part"); }

// ---------- Addresses ----------
New("addr-dec"); Part("n0", "NOT"); Part("n1", "NOT");
W("IN:A0", "n0.A"); W("IN:A1", "n1.A");
string[][] sel = [["n0.Y", "n1.Y"], ["IN:A0", "n1.Y"], ["n0.Y", "IN:A1"], ["IN:A0", "IN:A1"]];
for (int k = 0; k < 4; k++)
{
    Part("a" + k, "AND"); Part("e" + k, "AND");
    W(sel[k][0], $"a{k}.A"); W(sel[k][1], $"a{k}.B"); W($"a{k}.Y", $"e{k}.A"); W("IN:EN", $"e{k}.B"); W($"e{k}.Y", "OUT:Y" + k);
}
Check("Decoder from gates"); Fair("Decoder");
Single("addr-dec", "DEC2"); Check("addr-dec with the DEC2 part");
New("addr-cell"); Part("h", "HOLD"); Part("l", "AND"); Part("o", "AND");
W("IN:D", "h.D"); W("IN:SEL", "l.A"); W("IN:WE", "l.B"); W("l.Y", "h.LOAD"); W("h.Q", "o.A"); W("IN:SEL", "o.B"); W("o.Y", "OUT:Q");
Check("Memory cell from HOLD + ANDs"); Fair("Memory cell");

// RAM from 4 REG4s, a decoder for the writes and a MUX4 tree for the reads.
void Ram4(string a0, string a1, string d, string we, string q)
{
    Part("dec", "DEC2"); W(a0, "dec.A0"); W(a1, "dec.A1"); W(we, "dec.EN");
    for (int k = 0; k < 4; k++) { Part("w" + k, "REG4"); W(d, $"w{k}.D"); W($"dec.Y{k}", $"w{k}.LOAD"); }
    Part("m01", "MUX4"); Part("m23", "MUX4"); Part("mq", "MUX4");
    W(a0, "m01.SEL"); W("w0.Q", "m01.A"); W("w1.Q", "m01.B");
    W(a0, "m23.SEL"); W("w2.Q", "m23.A"); W("w3.Q", "m23.B");
    W(a1, "mq.SEL"); W("m01.O", "mq.A"); W("m23.O", "mq.B"); W("mq.O", q);
}
New("addr-ram"); Ram4("IN:A0", "IN:A1", "IN:D", "IN:WE", "OUT:Q"); Check("RAM from REG4s, DEC2 and MUX4s"); Fair("RAM");
New("addr-ram"); Part("j", "JOIN4"); Part("r", "RAM16x4");
W("IN:A0", "j.B0"); W("IN:A1", "j.B1"); W("j.OUT", "r.A"); W("IN:D", "r.D"); W("IN:WE", "r.WE"); W("r.Q", "OUT:Q");
Check("RAM with the RAM16x4 part");

// ---------- Structures ----------
New("st-rom"); Part("rom", Library.Rom); parts["rom"].Data = "3141592653589793"; W("IN:A", "rom.A"); W("rom.Q", "OUT:Q");
Check("ROM holding the digits of pi"); Fair("ROM");

// Stack: four REG4s that shift down on a push and up on a pop.
void Stack(string d, string push, string pop, string top, string second)
{
    Part("any", "OR"); W(push, "any.A"); W(pop, "any.B");
    for (int k = 0; k < 4; k++) { Part("s" + k, "REG4"); Part("p" + k, "MUX4"); W("any.Y", $"s{k}.LOAD"); W(push, $"p{k}.SEL"); W($"p{k}.O", $"s{k}.D"); }
    W(d, "p0.B"); for (int k = 1; k < 4; k++) W($"s{k - 1}.Q", $"p{k}.B");
    for (int k = 0; k < 3; k++) W($"s{k + 1}.Q", $"p{k}.A");
    W("s0.Q", top); if (second is not null) W("s1.Q", second);
}
New("st-stack"); Stack("IN:D", "IN:PUSH", "IN:POP", "OUT:TOP", null); Check("Stack from REG4s + MUX4s"); Fair("Stack");

// Queue: four REG4s, two COUNT2 pointers, a DEC2 for writes, MUX4s for the front.
void Queue(string d, string push, string pop, string front)
{
    Part("wp", "COUNT2"); Part("rp", "COUNT2"); W(push, "wp.EN"); W(pop, "rp.EN");
    Part("dec", "DEC2"); W("wp.Q0", "dec.A0"); W("wp.Q1", "dec.A1"); W(push, "dec.EN");
    for (int k = 0; k < 4; k++) { Part("w" + k, "REG4"); W(d, $"w{k}.D"); W($"dec.Y{k}", $"w{k}.LOAD"); }
    Part("m01", "MUX4"); Part("m23", "MUX4"); Part("mq", "MUX4");
    W("rp.Q0", "m01.SEL"); W("w0.Q", "m01.A"); W("w1.Q", "m01.B");
    W("rp.Q0", "m23.SEL"); W("w2.Q", "m23.A"); W("w3.Q", "m23.B");
    W("rp.Q1", "mq.SEL"); W("m01.O", "mq.A"); W("m23.O", "mq.B"); W("mq.O", front);
}
New("st-queue"); Queue("IN:D", "IN:PUSH", "IN:POP", "OUT:FRONT"); Check("Queue from REG4s, COUNT2s, DEC2, MUX4s"); Fair("Queue");

// 4-bit equality from XNORs and ANDs, into an AND with an extra condition.
void Equal4(string a, string b, string extra, string result)
{
    Part("ea", "SPLIT4"); Part("eb", "SPLIT4"); W(a, "ea.IN"); W(b, "eb.IN");
    for (int k = 0; k < 4; k++) { Part("x" + k, "XNOR"); W("ea.B" + k, $"x{k}.A"); W("eb.B" + k, $"x{k}.B"); }
    Part("e01", "AND"); Part("e23", "AND"); Part("eall", "AND"); Part("eok", "AND");
    W("x0.Y", "e01.A"); W("x1.Y", "e01.B"); W("x2.Y", "e23.A"); W("x3.Y", "e23.B"); W("e01.Y", "eall.A"); W("e23.Y", "eall.B");
    W("eall.Y", "eok.A"); W(extra, "eok.B"); W("eok.Y", result);
}
New("st-cache"); Part("tag", "REG4"); Part("valid", "HOLD"); Part("one", "HIGH");
W("IN:A", "tag.D"); W("IN:FILL", "tag.LOAD"); W("one.Y", "valid.D"); W("IN:FILL", "valid.LOAD");
Equal4("IN:A", "tag.Q", "valid.Q", "OUT:HIT"); Check("Cache from REG4, HOLD and an equality check"); Fair("Cache");

// ---------- Contracts ----------
New("parity-check"); Part("x1", "XOR"); Part("x2", "XOR"); Part("x3", "XOR"); Part("x4", "XOR");
W("IN:D0", "x1.A"); W("IN:D1", "x1.B"); W("x1.Y", "x2.A"); W("IN:D2", "x2.B"); W("x2.Y", "x3.A"); W("IN:D3", "x3.B"); W("x3.Y", "x4.A"); W("IN:P", "x4.B"); W("x4.Y", "OUT:ERROR");
Check("Parity check"); Fair("Parity check");
// ROM: A3 and A2 both 0. IO: both 1. RAM: everything else.
New("mem-map"); Part("rom", "NOR"); Part("io", "AND"); Part("any", "OR"); Part("ram", "NOR");
W("IN:A3", "rom.A"); W("IN:A2", "rom.B"); W("IN:A3", "io.A"); W("IN:A2", "io.B"); W("rom.Y", "any.A"); W("io.Y", "any.B"); W("any.Y", "ram.A"); W("any.Y", "ram.B");
W("rom.Y", "OUT:ROM_CS"); W("ram.Y", "OUT:RAM_CS"); W("io.Y", "OUT:IO_CS");
Check("Memory map"); Fair("Memory map");
New("write-protect"); Part("lk", "AND"); Part("den", "AND"); Part("nl", "NOT"); Part("w", "AND");
W("IN:LOCK", "lk.A"); W("IN:A3", "lk.B"); W("lk.Y", "den.A"); W("IN:WE", "den.B"); W("den.Y", "OUT:DENIED");
W("lk.Y", "nl.A"); W("nl.Y", "w.A"); W("IN:WE", "w.B"); W("w.Y", "OUT:WRITE");
Check("Write protect"); Fair("Write protect");

New("missed-call"); SrLatch("IN:RING", "IN:SEEN", "OUT:LAMP"); Check("Missed-call lamp"); Fair("Missed-call lamp");
New("alarm"); SrLatch("IN:ARM", "IN:DISARM", "OUT:ARMED"); Part("s", "AND"); W("nr.Y", "s.A"); W("IN:DOOR", "s.B"); W("s.Y", "OUT:SIREN");
Check("Alarm panel"); Fair("Alarm panel");
New("push-lamp"); Part("prev", "REG"); Part("np", "NOT"); Part("edge", "AND"); Part("t", "TOGGLE");
W("IN:PRESS", "prev.D"); W("prev.Q", "np.A"); W("IN:PRESS", "edge.A"); W("np.Y", "edge.B"); W("edge.Y", "t.T"); W("t.Q", "OUT:LAMP");
Check("Push-button lamp"); Fair("Push-button lamp");
New("chime"); Part("prev", "REG"); Part("np", "NOT"); Part("edge", "AND");
W("IN:PRESS", "prev.D"); W("prev.Q", "np.A"); W("IN:PRESS", "edge.A"); W("np.Y", "edge.B"); W("edge.Y", "OUT:PULSE");
Check("Doorbell chime"); Fair("Doorbell chime");
New("debounce"); Part("r1", "REG"); Part("r2", "REG"); Part("a", "AND"); Part("b", "AND");
W("IN:IN", "r1.D"); W("r1.Q", "r2.D"); W("IN:IN", "a.A"); W("r1.Q", "a.B"); W("a.Y", "b.A"); W("r2.Q", "b.B"); W("b.Y", "OUT:OUT");
Check("Flipper debouncer"); Fair("Flipper debouncer");
New("replay"); Part("one", "HIGH"); Part("l", "REG4"); Part("b", "REG4");
W("one.Y", "l.LOAD"); W("one.Y", "b.LOAD"); W("IN:VAL", "l.D"); W("l.Q", "b.D"); W("l.Q", "OUT:LAST"); W("b.Q", "OUT:BEFORE");
Check("Instant replay"); Fair("Instant replay");
New("pattern-lock"); Part("r1", "REG"); Part("r2", "REG"); Part("r3", "REG"); Part("n2", "NOT"); Part("a", "AND"); Part("b", "AND"); Part("c", "AND");
W("IN:KNOCK", "r1.D"); W("r1.Q", "r2.D"); W("r2.Q", "r3.D"); W("r2.Q", "n2.A");
W("IN:KNOCK", "a.A"); W("r1.Q", "a.B"); W("a.Y", "b.A"); W("n2.Y", "b.B"); W("b.Y", "c.A"); W("r3.Q", "c.B"); W("c.Y", "OUT:OPEN");
Check("Knock lock"); Fair("Knock lock");
New("lift");
for (int k = 0; k < 3; k++)
{
    Part("h" + k, "HOLD"); Part("o" + k, "OR"); Part("n" + k, "NOT");
    W($"IN:CALL{k}", $"o{k}.A"); W($"IN:AT{k}", $"o{k}.B"); W($"o{k}.Y", $"h{k}.LOAD"); W($"IN:AT{k}", $"n{k}.A"); W($"n{k}.Y", $"h{k}.D"); W($"h{k}.Q", $"OUT:LAMP{k}");
}
Check("Lift call lamps"); Fair("Lift call lamps");

// Car park: a 2-bit up/down counter that stops at 0 and 3, from REGs and gates.
New("car-park"); Part("r0", "REG"); Part("r1", "REG"); Part("nl", "NOT"); Part("ne", "NOT"); Part("up", "AND"); Part("dn", "AND");
W("IN:LEAVE", "nl.A"); W("IN:ENTER", "ne.A"); W("IN:ENTER", "up.A"); W("nl.Y", "up.B"); W("IN:LEAVE", "dn.A"); W("ne.Y", "dn.B");
Part("full", "AND"); Part("n0", "NOT"); Part("n1", "NOT"); Part("empty", "AND");
W("r0.Q", "full.A"); W("r1.Q", "full.B"); W("r0.Q", "n0.A"); W("r1.Q", "n1.A"); W("n0.Y", "empty.A"); W("n1.Y", "empty.B");
W("full.Y", "OUT:FULL"); W("empty.Y", "OUT:EMPTY");
// Count up unless full, down unless empty: go = (up AND NOT full) OR (dn AND NOT empty). Bit 0 flips on go;
// bit 1 flips going up when bit 0 is 1, and going down when bit 0 is 0.
Part("nf", "NOT"); Part("nem", "NOT"); Part("u", "AND"); Part("d", "AND"); Part("go", "OR"); Part("x0", "XOR");
W("full.Y", "nf.A"); W("empty.Y", "nem.A"); W("up.Y", "u.A"); W("nf.Y", "u.B"); W("dn.Y", "d.A"); W("nem.Y", "d.B");
W("u.Y", "go.A"); W("d.Y", "go.B"); W("r0.Q", "x0.A"); W("go.Y", "x0.B"); W("x0.Y", "r0.D");
Part("uc", "AND"); Part("dc", "AND"); Part("c", "OR"); Part("x1", "XOR");
W("u.Y", "uc.A"); W("r0.Q", "uc.B"); W("d.Y", "dc.A"); W("n0.Y", "dc.B"); W("uc.Y", "c.A"); W("dc.Y", "c.B"); W("r1.Q", "x1.A"); W("c.Y", "x1.B"); W("x1.Y", "r1.D");
Check("Car park sign"); Fair("Car park sign");

New("code-lock"); Part("code", "REG4"); W("IN:KEY", "code.D"); W("IN:SET", "code.LOAD");
Equal4("IN:KEY", "code.Q", "IN:ENTER", "OUT:OPEN"); Check("Code lock"); Fair("Code lock");

// High score: SCORE > BEST when BEST - SCORE borrows: BEST + NOT SCORE + 1 has no carry out.
New("high-score"); Part("best", "REG4"); Part("ss", "SPLIT4"); Part("sb", "SPLIT4"); Part("one", "HIGH");
W("IN:SCORE", "ss.IN"); W("best.Q", "sb.IN"); W("IN:SCORE", "best.D"); W("best.Q", "OUT:BEST");
for (int b = 0; b < 4; b++) { Part("n" + b, "NOT"); Part("f" + b, "FULL ADD"); W("ss.B" + b, $"n{b}.A"); W($"n{b}.Y", $"f{b}.A"); W("sb.B" + b, $"f{b}.B"); }
W("one.Y", "f0.CIN"); for (int b = 1; b < 4; b++) W($"f{b - 1}.COUT", $"f{b}.CIN");
Part("nc", "NOT"); Part("ld", "AND"); W("f3.COUT", "nc.A"); W("nc.Y", "ld.A"); W("IN:DONE", "ld.B"); W("ld.Y", "best.LOAD");
Check("High-score keeper"); Fair("High-score keeper");

New("sold-out"); Part("dec", "DEC2"); W("IN:A0", "dec.A0"); W("IN:A1", "dec.A1"); W("IN:SOLD", "dec.EN");
Part("nr", "NOT"); W("IN:REFILL", "nr.A");
Part("m01", "MUX"); Part("m23", "MUX"); Part("mq", "MUX");
for (int k = 0; k < 4; k++)
{
    Part("h" + k, "HOLD"); Part("o" + k, "OR"); Part("d" + k, "AND");
    W($"dec.Y{k}", $"o{k}.A"); W("IN:REFILL", $"o{k}.B"); W($"o{k}.Y", $"h{k}.LOAD"); W("nr.Y", $"h{k}.D");
}
W("IN:A0", "m01.SEL"); W("h0.Q", "m01.A"); W("h1.Q", "m01.B"); W("IN:A0", "m23.SEL"); W("h2.Q", "m23.A"); W("h3.Q", "m23.B");
W("IN:A1", "mq.SEL"); W("m01.OUT", "mq.A"); W("m23.OUT", "mq.B"); W("mq.OUT", "OUT:EMPTY");
Check("Sold-out lights"); Fair("Sold-out lights");

New("presets"); Part("j", "JOIN4"); Part("r", "RAM16x4");
W("IN:P0", "j.B0"); W("IN:P1", "j.B1"); W("j.OUT", "r.A"); W("IN:FREQ", "r.D"); W("IN:STORE", "r.WE"); W("r.Q", "OUT:TUNE");
Check("Radio presets with a RAM16x4"); Fair("Radio presets");
New("presets"); Ram4("IN:P0", "IN:P1", "IN:FREQ", "IN:STORE", "OUT:TUNE"); Check("Radio presets from REG4s");

// Lap log: a 4-bit counter from two COUNT2s makes the write address.
void Counter4(string en, string addr)
{
    Part("lo", "COUNT2"); Part("hi", "COUNT2"); Part("c1", "AND"); Part("c2", "AND"); Part("cj", "JOIN4");
    W(en, "lo.EN"); W("lo.Q0", "c1.A"); W("lo.Q1", "c1.B"); W("c1.Y", "c2.A"); W(en, "c2.B"); W("c2.Y", "hi.EN");
    W("lo.Q0", "cj.B0"); W("lo.Q1", "cj.B1"); W("hi.Q0", "cj.B2"); W("hi.Q1", "cj.B3"); W("cj.OUT", addr);
}
New("lap-log"); Part("r", "RAM16x4"); Part("m", "MUX4");
Counter4("IN:LOG", "m.B"); W("IN:READ", "m.A"); W("IN:LOG", "m.SEL"); W("m.O", "r.A"); W("IN:LAP", "r.D"); W("IN:LOG", "r.WE"); W("r.Q", "OUT:Q");
Check("Lap time log"); Fair("Lap time log");

New("calendar"); Part("rom", Library.Rom); parts["rom"].Data = "0303232332323000"; W("IN:MONTH", "rom.A"); W("rom.Q", "OUT:EXTRA");
Check("Calendar chip"); Fair("Calendar chip");

// Undo: the stack, plus a row of HOLDs that shift a 1 in on a save and out on an undo.
New("undo"); Stack("IN:VAL", "IN:SAVE", "IN:UNDO", "OUT:OUT", null); Part("one", "HIGH");
for (int k = 0; k < 4; k++) { Part("u" + k, "HOLD"); Part("um" + k, "MUX"); W("any.Y", $"u{k}.LOAD"); W("IN:SAVE", $"um{k}.SEL"); W($"um{k}.OUT", $"u{k}.D"); }
W("one.Y", "um0.B"); for (int k = 1; k < 4; k++) W($"u{k - 1}.Q", $"um{k}.B");
for (int k = 0; k < 3; k++) W($"u{k + 1}.Q", $"um{k}.A");
W("u0.Q", "OUT:CAN_UNDO"); Check("Undo history"); Fair("Undo history");

// ---------- Bitsy Robotics ----------
New("b-bump");
Part("lr", "NOR"); Part("ls", "NOR"); W("IN:RESET", "lr.A"); W("ls.Y", "lr.B"); W("IN:HIT_L", "ls.A"); W("lr.Y", "ls.B"); W("lr.Y", "OUT:WARN_L");
Part("rr", "NOR"); Part("rs", "NOR"); W("IN:RESET", "rr.A"); W("rs.Y", "rr.B"); W("IN:HIT_R", "rs.A"); W("rr.Y", "rs.B"); W("rr.Y", "OUT:WARN_R");
Check("Bump flags"); Fair("Bump flags");
New("b-trail"); Part("j", "JOIN4");
for (int b = 0; b < 4; b++) { Part("r" + b, "REG"); W($"r{b}.Q", "j.B" + b); if (b > 0) W($"r{b - 1}.Q", $"r{b}.D"); }
W("IN:HIT", "r0.D"); W("j.OUT", "OUT:LOG"); Check("Bump log"); Fair("Bump log");
New("b-route"); Part("r", "RAM16x4"); W("IN:STEP", "r.A"); W("IN:TURN", "r.D"); W("IN:REC", "r.WE"); W("r.Q", "OUT:DIR");
Check("Route memory"); Fair("Route memory");
New("b-parcels"); Part("q", "MUX4"); Queue("IN:ROOM", "IN:LOAD", "IN:DROP", "q.A");
Part("eq", "XNOR"); Part("eq1", "XNOR"); Part("e", "AND");
W("wp.Q0", "eq.A"); W("rp.Q0", "eq.B"); W("wp.Q1", "eq1.A"); W("rp.Q1", "eq1.B"); W("eq.Y", "e.A"); W("eq1.Y", "e.B");
W("e.Y", "q.SEL"); W("q.O", "OUT:NEXT"); W("e.Y", "OUT:EMPTY");
Check("Parcel queue"); Fair("Parcel queue");

// ---------- Cellar Memory ----------
New("c-latch"); Part("sd", "SPLIT4"); Part("j", "JOIN4"); W("IN:D", "sd.IN"); W("j.OUT", "OUT:Q");
for (int b = 0; b < 4; b++) DLatch("b" + b, "sd.B" + b, "IN:EN", "j.B" + b);
Check("Quad latch"); Fair("Quad latch");
New("c-register"); Part("r", "REG4"); Part("m", "MUX4"); Part("ld", "OR");
W("IN:CLR", "m.SEL"); W("IN:D", "m.A"); W("m.O", "r.D"); W("IN:LOAD", "ld.A"); W("IN:CLR", "ld.B"); W("ld.Y", "r.LOAD"); W("r.Q", "OUT:Q");
Check("Register chip"); Fair("Register chip");
New("c-select"); Part("s", "SPLIT4"); Part("dec", "DEC2"); W("IN:A", "s.IN"); W("s.B2", "dec.A0"); W("s.B3", "dec.A1"); W("IN:EN", "dec.EN");
for (int k = 0; k < 4; k++) W($"dec.Y{k}", "OUT:CS" + k);
Check("Bank select"); Fair("Bank select");
New("c-sram"); Part("r", "RAM16x4"); Part("m", "MUX4"); W("IN:A", "r.A"); W("IN:D", "r.D"); W("IN:WE", "r.WE"); W("IN:OE", "m.SEL"); W("r.Q", "m.B"); W("m.O", "OUT:Q");
Check("SRAM bank"); Fair("SRAM bank");
New("c-boot"); Part("rom", Library.Rom); parts["rom"].Data = "1BADB002C0FFEE42"; Counter4("IN:RUN", "rom.A"); W("rom.Q", "OUT:CODE");
Check("Boot ROM"); Fair("Boot ROM");
New("c-stack"); Stack("IN:D", "IN:PUSH", "IN:POP", "OUT:X", "OUT:Y"); Check("Calculator stack"); Fair("Calculator stack");

// Cache module: per line a tag REG4 (3 bits used), a valid HOLD and a data REG4; A0 picks the line.
New("c-cache"); Part("sa", "SPLIT4"); Part("tj", "JOIN4"); Part("one", "HIGH"); Part("n0", "NOT");
W("IN:A", "sa.IN"); W("sa.B1", "tj.B0"); W("sa.B2", "tj.B1"); W("sa.B3", "tj.B2"); W("sa.B0", "n0.A");
for (int k = 0; k < 2; k++)
{
    Part("f" + k, "AND"); W(k == 0 ? "n0.Y" : "sa.B0", $"f{k}.A"); W("IN:FILL", $"f{k}.B");
    Part("t" + k, "REG4"); Part("v" + k, "HOLD"); Part("d" + k, "REG4");
    W("tj.OUT", $"t{k}.D"); W($"f{k}.Y", $"t{k}.LOAD"); W("one.Y", $"v{k}.D"); W($"f{k}.Y", $"v{k}.LOAD"); W("IN:D", $"d{k}.D"); W($"f{k}.Y", $"d{k}.LOAD");
}
Part("mt", "MUX4"); Part("md", "MUX4"); Part("mv", "MUX");
W("sa.B0", "mt.SEL"); W("t0.Q", "mt.A"); W("t1.Q", "mt.B"); W("sa.B0", "md.SEL"); W("d0.Q", "md.A"); W("d1.Q", "md.B");
W("sa.B0", "mv.SEL"); W("v0.Q", "mv.A"); W("v1.Q", "mv.B");
Equal4("tj.OUT", "mt.O", "mv.OUT", "OUT:HIT"); Part("mo", "MUX4"); W("eok.Y", "mo.SEL"); W("md.O", "mo.B"); W("mo.O", "OUT:Q");
Check("Cache module"); Fair("Cache module");

// Every lesson and contract has a reference solution above.
// Right after the basics the contract board has jobs, and each chapter opens only after the one before.
{
    var basics = new SaveGame { Completed = new HashSet<string>(Career.Lessons.Where(l => l.Chapter == "Basics").Select(l => l.Id)) };
    Career.RefillBoard(basics);
    Expect(basics.Board.Count >= 3, $"the contract board has {basics.Board.Count} jobs right after the basics");
    var chapters = Career.Lessons.Select(l => l.Chapter).Distinct().ToList();
    bool order = true;
    for (int k = 1; k < chapters.Count; k++)
    {
        var first = Career.Lessons.First(l => l.Chapter == chapters[k]);
        var before = new SaveGame { Completed = new HashSet<string>(Career.Lessons.TakeWhile(l => l != first).Select(l => l.Id)) };
        var gap = new SaveGame { Completed = new HashSet<string>(before.Completed.Where(id => id != Career.Lessons.Last(l => l.Chapter == chapters[k - 1]).Id)) };
        order &= Career.IsUnlocked(first, before) && !Career.IsUnlocked(first, gap);
    }
    Expect(order, $"chapters open in order: {string.Join(" > ", chapters)}");
}

// Every contract on the random board can be reached: what it requires exists.
foreach (var c in Career.Pool.Concat(Career.Story))
    foreach (var r in c.Requires)
        if (Library.Levels.All(l => l.Id != r)) { Console.WriteLine($"  {c.Id} requires missing level {r}: FAIL"); fails++; }

// Every text the player sees from the levels, parts, guides and achievements has a German translation.
{
    var texts = new List<string>();
    foreach (var l in Library.Levels)
    {
        texts.AddRange([l.Title, l.Description, l.Chapter]);
        if (l.Contact is { } c) texts.Add(c);
    }
    texts.AddRange(Library.Chips.Values.Select(c => c.Summary));
    foreach (var l in Library.Levels)
        if (LessonGuides.For(l.Id) is { } g)
        {
            texts.Add(g.Heading); texts.AddRange(g.Explain); texts.AddRange(g.Tips);
            foreach (var q in g.Quiz) { texts.Add(q.Question); texts.Add(q.Why); texts.AddRange(q.Answers.Where(a => a.Any(char.IsLetter))); }
        }
    foreach (var a in Achievements.All) texts.AddRange([a.Title, a.Description]);
    // The table itself, so words that stay the same in German (Sandbox) count as translated.
    var german = (Dictionary<string, string>)typeof(Loc).GetProperty("De", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!.GetValue(null)!;
    // Part names, pins and formulas (no lower-case letters) stay as they are.
    var missing = texts.Where(t => !string.IsNullOrEmpty(t) && t.Any(char.IsLower) && !german.ContainsKey(t)).Distinct().ToList();
    foreach (var t in missing) Console.WriteLine("  no German for: " + System.Text.Json.JsonSerializer.Serialize(t, new System.Text.Json.JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
    Expect(missing.Count == 0, $"German translations ({missing.Count} missing)");
}

Console.WriteLine(fails == 0 ? "All checks passed." : $"{fails} check(s) failed.");
return fails == 0 ? 0 : 1;
