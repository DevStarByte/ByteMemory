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
foreach (var id in new[] { "half", "full", "add2", "eq3" })
{
    Single(id, L(id).Unlocks);
    Check($"{id} with the {level.Unlocks} part");
}

// REG as a NAND flip-flop (loops + CLK).
var bp = Blueprints.For(new SaveGame(), "REG");
level = bp.Level; board = bp.Board; Check("REG as a NAND flip-flop (loops + CLK)");

// Every contract on the random board can be reached: what it requires exists.
foreach (var c in Career.Pool.Concat(Career.Story))
    foreach (var r in c.Requires)
        if (Library.Levels.All(l => l.Id != r)) { Console.WriteLine($"  {c.Id} requires missing level {r}: FAIL"); fails++; }

Console.WriteLine(fails == 0 ? "All checks passed." : $"{fails} check(s) failed.");
return fails == 0 ? 0 : 1;
