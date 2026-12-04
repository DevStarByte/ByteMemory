namespace ByteMemory.Sim;

/// <summary>All chip types and the campaign levels.</summary>
public static class Library
{

    static bool Bit(int v, int b) => ((v >> b) & 1) == 1;

    /// <summary>Pin names for a number: Pins("B", 4) is B0, B1, B2, B3 (B0 is the low bit).</summary>
    static string[] Pins(string name, int count) => Enumerable.Range(0, count).Select(b => name + b).ToArray();


    public static readonly Dictionary<string, ChipSpec> Chips = new ChipSpec[]
    {
        new() { Name = "NAND", Summary = "Y is 0 only when A and B are both 1, otherwise 1. \"Not AND\": every other gate can be built from NANDs.", Cost = 2, Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [!(i[0] && i[1])], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "NOT", Summary = "Flips the signal: Y is 1 when A is 0, and 0 when A is 1.", Cost = 2,  Inputs = ["A"], Outputs = ["Y"], Eval = i => [!i[0]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "AND", Summary = "Y is 1 only when A and B are both 1.", Cost = 3,  Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [i[0] && i[1]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "OR", Summary = "Y is 1 when A or B (or both) is 1.", Cost = 3,   Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [i[0] || i[1]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "NOR", Summary = "Y is 1 only when A and B are both 0. \"Not OR\": like NAND, every other gate can be built from NORs.", Cost = 4, Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [!(i[0] || i[1])], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "XOR", Summary = "Y is 1 when A and B differ, 0 when they are the same.", Cost = 4,  Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [i[0] ^ i[1]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "XNOR", Summary = "Y is 1 when A and B are the same, 0 when they differ. An equality check for one bit.", Cost = 5, Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [i[0] == i[1]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "HALF ADD", Summary = "Adds two bits. SUM is the low bit of A + B, CARRY is 1 when both are 1 (1 + 1 = 10 in binary).", Cost = 6, Inputs = ["A", "B"], Outputs = ["SUM", "CARRY"], Eval = i => [i[0] ^ i[1], i[0] && i[1]], Category = ChipCategory.Arithmetic },
        new() { Name = "FULL ADD", Summary = "Adds three bits: A + B + CIN. SUM is the low bit, COUT the carry into the next column.", Cost = 9, Inputs = ["A", "B", "CIN"], Outputs = ["SUM", "COUT"],
                Eval = i => { int s = (i[0] ? 1 : 0) + (i[1] ? 1 : 0) + (i[2] ? 1 : 0); return [Bit(s, 0), Bit(s, 1)]; }, Category = ChipCategory.Arithmetic },
        new() { Name = "MUX", Summary = "A switch: OUT follows A when SEL is 0, and B when SEL is 1.", Cost = 6, Inputs = ["SEL", "A", "B"], Outputs = ["OUT"], Eval = i => [i[0] ? i[2] : i[1]], Category = ChipCategory.Routing },
        new() { Name = "ADD2", Summary = "Adds two 2-bit numbers (0 to 3 each). A0 and B0 are the low bits; S2 S1 S0 is the sum (0 to 6).", Cost = 14, Inputs = ["A0", "A1", "B0", "B1"], Outputs = ["S0", "S1", "S2"],
                Eval = i => { int s = (i[0] ? 1 : 0) + (i[1] ? 2 : 0) + (i[2] ? 1 : 0) + (i[3] ? 2 : 0); return [Bit(s, 0), Bit(s, 1), Bit(s, 2)]; }, Category = ChipCategory.Arithmetic },
        new() { Name = "EQ3", Summary = "EQ is 1 when the 3-bit numbers A and B are equal.", Cost = 12, Inputs = ["A0", "A1", "A2", "B0", "B1", "B2"], Outputs = ["EQ"],
                Eval = i => [i[0] == i[3] && i[1] == i[4] && i[2] == i[5]], Category = ChipCategory.Routing },
        // Buses (shared with ByteCPU): splitting a 4-bit bus into its wires and joining wires into a bus. Only wiring, so free.
        // A steady 1 (shared with ByteCPU): an unwired input already reads 0. Free, like a wire.
        new() { Name = "HIGH", Summary = "Always 1. Wire it to an input that should stay on, like a LOAD that stores on every tick. An input with nothing wired to it reads 0.", Cost = 0,
                Inputs = [], Outputs = ["Y"], Eval = _ => [true], Category = ChipCategory.Routing },
        new() { Name = "SPLIT4", Summary = "Splits a 4-bit bus into its four wires: B0 is the low bit (worth 1), B3 the high bit (worth 8).", Cost = 0,
                Inputs = ["IN"], InWidths = [4], Outputs = Pins("B", 4), Eval = i => i, Category = ChipCategory.Routing },
        new() { Name = "JOIN4", Summary = "Joins four wires into a 4-bit bus: B0 is the low bit (worth 1), B3 the high bit (worth 8).", Cost = 0,
                Inputs = Pins("B", 4), Outputs = ["OUT"], OutWidths = [4], Eval = i => i, Category = ChipCategory.Routing },
        // Memory parts: their outputs are what they stored on the previous clock tick.
        new() { Name = "REG", Summary = "Memory: on each clock tick, stores D. Q shows what D was one tick ago.", Cost = 5, Inputs = ["D"], Outputs = ["Q"], Category = ChipCategory.Memory,
                StateBits = 1, Next = (i, s) => i[0] ? 1 : 0, Eval = _ => [false] },
        new() { Name = "TOGGLE", Summary = "Memory: on each clock tick where T is 1, Q flips. When T is 0, Q stays.", Cost = 8, Inputs = ["T"], Outputs = ["Q"], Category = ChipCategory.Memory,
                StateBits = 1, Next = (i, s) => s ^ (i[0] ? 1 : 0), Eval = _ => [false] },
        new() { Name = "HOLD", Summary = "Memory: on a tick where LOAD is 1, stores D. Otherwise Q keeps its value.", Cost = 10, Inputs = ["D", "LOAD"], Outputs = ["Q"], Category = ChipCategory.Memory,
                StateBits = 1, Next = (i, s) => i[1] ? (i[0] ? 1 : 0) : s, Eval = _ => [false] },
        new() { Name = "COUNT2", Summary = "Memory: a 2-bit counter. On each tick where EN is 1, Q1 Q0 counts up by one (0, 1, 2, 3, then back to 0).", Cost = 16, Inputs = ["EN"], Outputs = ["Q0", "Q1"], Category = ChipCategory.Memory,
                StateBits = 2, Next = (i, s) => i[0] ? s + 1 : s, Eval = _ => [false, false] },
        new() { Name = "DEC2", Summary = "Address decoder: the output Y numbered by A1 A0 is 1, the other three are 0. With EN at 0, all four are 0.", Cost = 20,
                Inputs = ["A0", "A1", "EN"], Outputs = ["Y0", "Y1", "Y2", "Y3"], Category = ChipCategory.Routing,
                Eval = i => { int a = N(i, 0, 2); return [i[2] && a == 0, i[2] && a == 1, i[2] && a == 2, i[2] && a == 3]; } },
        // Shared with ByteCPU: same name, pins and cost.
        new() { Name = "MUX4", Summary = "A 4-bit switch: O follows A when SEL is 0, and B when SEL is 1.", Cost = 24,
                Inputs = ["SEL", "A", "B"], InWidths = [1, 4, 4], Outputs = ["O"], OutWidths = [4],
                Eval = i => B4(i[0] ? N(i, 5, 4) : N(i, 1, 4), 4), Category = ChipCategory.Routing },
        // Shared with ByteCPU: same name, pins and cost.
        new() { Name = "REG4", Summary = "Memory: a 4-bit register. On a tick where LOAD is 1, stores D. Q shows what's stored.", Cost = 40,
                Inputs = ["D", "LOAD"], InWidths = [4, 1], Outputs = ["Q"], OutWidths = [4], Category = ChipCategory.Memory,
                StateBits = 4, Next = (i, s) => i[4] ? N(i, 0, 4) : s, Eval = _ => new bool[4] },
        new() { Name = "RAM16x4", Summary = "Memory: 16 addresses of 4 bits each. Q always shows what's stored at address A. On a tick where WE is 1, D is written to address A.", Cost = 320,
                Inputs = ["A", "D", "WE"], InWidths = [4, 4, 1], Outputs = ["Q"], OutWidths = [4], Category = ChipCategory.Memory,
                StateBits = 64, DirectInputs = [0, 1, 2, 3],
                Next = (i, s) => i[8] ? s & ~(0xFL << 4 * N(i, 0, 4)) | (long)N(i, 4, 4) << 4 * N(i, 0, 4) : s,
                StateEval = (i, s) => Nibble((int)(s >> 4 * N(i, 0, 4)) & 15), Eval = _ => new bool[4] },
        // Its contents are set on the board (Node.Data), so the evaluator reads them itself.
        new() { Name = Rom, Summary = "Read-only memory: 16 addresses of 4 bits each, set on the board. Q shows what's stored at address A. Double-click it to edit its contents.", Cost = 120,
                Inputs = ["A"], InWidths = [4], Outputs = ["Q"], OutWidths = [4], Category = ChipCategory.Memory, Eval = _ => new bool[4] },
        // The clock itself, for building memory from NAND gates. The evaluator drives its output.
        new() { Name = "CLK", Summary = "The clock signal: 0 while the logic settles, then a short pulse of 1 on every tick. With it, NAND gates wired in loops can remember, just like a REG.", Cost = 1,
                Inputs = [], Outputs = ["CLK"], Category = ChipCategory.Memory, Eval = _ => [false] },
    }.ToDictionary(c => c.Name);

    /// <summary>
    /// Builds a clocked test from one 0/1 pattern per input and a reference model of the device:
    /// given this tick's inputs and the current state, the model returns the outputs and the next state.
    /// </summary>
    static SequenceTest Seq(string[] patterns, Func<bool[], int, (bool[] Out, int Next)> model)
    {
        int ticks = patterns[0].Length;
        var ins = new bool[ticks][];
        var exp = new bool[ticks][];
        int state = 0;
        for (int t = 0; t < ticks; t++)
        {
            ins[t] = patterns.Select(p => p[t] == '1').ToArray();
            (exp[t], state) = model(ins[t], state);
        }
        return new SequenceTest(ins, exp);
    }

    public const string Rom = "ROM16x4";

    /// <summary>The word at <paramref name="address"/> of a ROM's contents (<see cref="Node.Data"/>): one hex digit per address.</summary>
    public static int RomWord(string? data, int address) =>
        data is not null && address < data.Length && Uri.IsHexDigit(data[address]) ? Convert.ToInt32(data[address].ToString(), 16) : 0;

    static bool[] Nibble(int v) => B4(v, 4);

    static bool[] B4(int v, int count) => Enumerable.Range(0, count).Select(b => Bit(v, b)).ToArray();

    /// <summary>A 0/1 pattern, one character per tick.</summary>
    static int[] P(string bits) => bits.Select(c => c - '0').ToArray();

    /// <summary>Word <paramref name="k"/> of a state that packs 4-bit words, word 0 in the low bits.</summary>
    static int W4(long s, int k) => (int)(s >> 4 * k) & 15;
    static long Put(long s, int k, int v) => s & ~(15L << 4 * k) | (long)(v & 15) << 4 * k;

    /// <summary>
    /// A clocked test from one column of values per input terminal (a bus terminal's values are numbers) and
    /// a reference model: given this tick's terminal values and the state, it returns the output terminals'
    /// values and the next state.
    /// </summary>
    static SequenceTest Run(int[] inWidths, int[] outWidths, int[][] cols, Func<int[], long, (int[] Out, long Next)> model)
    {
        int ticks = cols[0].Length;
        var ins = new bool[ticks][];
        var exp = new bool[ticks][];
        long state = 0;
        for (int t = 0; t < ticks; t++)
        {
            var v = cols.Select(c => c[t]).ToArray();
            ins[t] = Flat(v, inWidths);
            (var outs, state) = model(v, state);
            exp[t] = Flat(outs, outWidths);
        }
        return new SequenceTest(ins, exp);
    }

    static bool[] Flat(int[] values, int[] widths) => values.SelectMany((v, k) => B4(v, widths[k])).ToArray();

    /// <summary>A clocked test from packed input rows (input 0 is the low bit), as in ByteCPU.</summary>
    static SequenceTest Ticks(int inputs, long[] rows, Func<bool[], int, (bool[] Out, int Next)> model)
    {
        var ins = new bool[rows.Length][];
        var exp = new bool[rows.Length][];
        int state = 0;
        for (int t = 0; t < rows.Length; t++)
        {
            ins[t] = Evaluator.Row(rows[t], inputs);
            (exp[t], state) = model(ins[t], state);
        }
        return new SequenceTest(ins, exp);
    }

    /// <summary>
    /// Test cases for a level with too many inputs to try them all: the <paramref name="must"/> rows (edge
    /// cases worth checking every time), then random rows up to <paramref name="count"/>. The seed keeps the
    /// cases the same on every run (and the same as in ByteCPU).
    /// </summary>
    static long[] Cases(int inputs, int count, int seed, params long[] must)
    {
        var rows = new List<long>(must.Distinct());
        ulong x = (ulong)seed;
        long space = 1L << inputs;
        while (rows.Count < Math.Min(count, space))
        {
            // SplitMix64: fixed here so the cases never change with the .NET version.
            ulong z = x += 0x9E3779B97F4A7C15;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EB;
            long r = (long)((z ^ (z >> 31)) % (ulong)space);
            if (!rows.Contains(r)) rows.Add(r);
        }
        return rows.ToArray();
    }

    const string PiDigits = "3141592653589793", BootCode = "1BADB002C0FFEE42";
    static readonly int[] MonthExtra = [0, 3, 0, 3, 2, 3, 2, 3, 3, 2, 3, 2, 3, 0, 0, 0];

    /// <summary>
    /// A queue of 4 words: words in the low 16 bits, the write pointer in bits 16-17 and the read pointer in
    /// bits 18-19. v is D, PUSH, POP; the output is the word at the front.
    /// </summary>
    static (int[] Out, long Next) Queue(int[] v, long s)
    {
        int w = (int)(s >> 16) & 3, r = (int)(s >> 18) & 3;
        long mem = s & 0xFFFF;
        int front = W4(mem, r);
        if (v[1] == 1) { mem = Put(mem, w, v[0]); w = (w + 1) & 3; }
        if (v[2] == 1) r = (r + 1) & 3;
        return ([front], mem | (long)w << 16 | (long)r << 18);
    }

    /// <summary>The parcel queue: <see cref="Queue"/> that shows 0 and EMPTY when nothing is waiting.</summary>
    static (int[] Out, long Next) Parcels(int[] v, long s)
    {
        bool empty = ((s >> 16) & 3) == ((s >> 18) & 3);
        var (front, next) = Queue(v, s);
        return ([empty ? 0 : front[0], empty ? 1 : 0], next);
    }

    /// <summary>The undo history: a 4-word stack (low 16 bits) and which places hold something (bits 16-19).</summary>
    static (int[] Out, long Next) Undo(int[] v, long s)
    {
        long data = s & 0xFFFF, used = s >> 16;
        var outs = new[] { W4(data, 0), (int)used & 1 };
        if (v[1] == 1) { data = (data << 4 | (long)v[0]) & 0xFFFF; used = (used << 1 | 1) & 15; }
        else if (v[2] == 1) { data >>= 4; used >>= 1; }
        return (outs, data | used << 16);
    }

    /// <summary>
    /// The lap log: 16 words in the state, plus a write pointer kept by the model itself (the test logs few
    /// enough laps that the model only ever runs once per test, in order).
    /// </summary>
    static Func<int[], long, (int[] Out, long Next)> LapLog()
    {
        int pointer = 0;
        return (v, s) =>
        {
            int address = v[1] == 1 ? pointer : v[2];
            var outs = new[] { W4(s, address) };
            if (v[1] == 1) { s = Put(s, pointer, v[0]); pointer = (pointer + 1) & 15; }
            return (outs, s);
        };
    }

    /// <summary>
    /// The two-line cache: each line is 8 bits (tag in bits 0-2, valid in bit 3, word in bits 4-7), line 0
    /// in the low byte. v is A, D, FILL.
    /// </summary>
    static (int[] Out, long Next) Cache(int[] v, long s)
    {
        int line = v[0] & 1, tag = v[0] >> 1;
        int bits = (int)(s >> 8 * line) & 0xFF;
        bool hit = (bits & 8) != 0 && (bits & 7) == tag;
        if (v[2] == 1) s = s & ~(0xFFL << 8 * line) | (long)(tag | 8 | v[1] << 4) << 8 * line;
        return ([hit ? 1 : 0, hit ? bits >> 4 : 0], s);
    }

    static int N(bool[] i, int from, int count)
    {
        int v = 0;
        for (int b = 0; b < count; b++) if (i[from + b]) v |= 1 << b;
        return v;
    }

    public static readonly Level[] Levels =
    [
        // ---------- Tutorial: build the basic chips, one lesson at a time ----------
        new() { Id = "not", Kind = LevelKind.Lesson, Title = "NOT", Unlocks = "NOT",
            Inputs = ["A"], Outputs = ["OUT"], Spec = Chips["NOT"].Eval,
            Description = "Every chip starts with a single gate. A NAND outputs 0 only when both of its inputs are 1.\n\nBuild a NOT: OUT must always be the opposite of A. The coach on the board will walk you through it." },
        new() { Id = "and", Kind = LevelKind.Lesson, Title = "AND", Unlocks = "AND",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["AND"].Eval,
            Description = "OUT is 1 only when A and B are both 1.\n\nYou now have NOT. NAND means \"not AND\"..." },
        new() { Id = "or", Kind = LevelKind.Lesson, Title = "OR", Unlocks = "OR",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["OR"].Eval,
            Description = "OUT is 1 when A or B (or both) is 1.\n\nHint: A OR B is the same as NOT(NOT A AND NOT B)." },
        new() { Id = "nor", Kind = LevelKind.Lesson, Title = "NOR", Unlocks = "NOR",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["NOR"].Eval,
            Description = "OUT is 1 only when A and B are both 0.\n\nNOR means \"not OR\", just as NAND means \"not AND\"." },
        new() { Id = "xor", Kind = LevelKind.Lesson, Title = "XOR", Unlocks = "XOR",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["XOR"].Eval,
            Description = "OUT is 1 when A and B differ.\n\nXOR is the heart of binary addition." },
        new() { Id = "xnor", Kind = LevelKind.Lesson, Title = "XNOR", Unlocks = "XNOR",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["XNOR"].Eval,
            Description = "OUT is 1 when A and B are the same.\n\nXNOR is the opposite of XOR: a one-bit equality check." },
        new() { Id = "half", Kind = LevelKind.Lesson, Title = "HALF ADD", Unlocks = "HALF ADD",
            Inputs = ["A", "B"], Outputs = ["SUM", "CARRY"], Spec = Chips["HALF ADD"].Eval,
            Description = "Add two 1-bit numbers. 1 + 1 = 10 in binary: SUM is the low bit, CARRY the high bit." },
        new() { Id = "full", Kind = LevelKind.Lesson, Title = "FULL ADD", Unlocks = "FULL ADD",
            Inputs = ["A", "B", "CIN"], Outputs = ["SUM", "COUT"], Spec = Chips["FULL ADD"].Eval,
            Description = "Add three bits: A + B + CIN. Chain these and you can add numbers of any width.\n\nHint: two half adders and one more gate." },
        new() { Id = "mux", Kind = LevelKind.Lesson, Title = "MUX", Unlocks = "MUX",
            Inputs = ["SEL", "A", "B"], Outputs = ["OUT"], Spec = Chips["MUX"].Eval,
            Description = "A multiplexer routes data. When SEL is 0, OUT = A. When SEL is 1, OUT = B." },
        new() { Id = "add2", Kind = LevelKind.Lesson, Title = "ADD2", Unlocks = "ADD2",
            Inputs = ["A0", "A1", "B0", "B1"], Outputs = ["S0", "S1", "S2"], Spec = Chips["ADD2"].Eval,
            Description = "Add two 2-bit numbers (0 to 3). A0 and B0 are the low bits. The result S2 S1 S0 goes up to 6." },
        new() { Id = "eq3", Kind = LevelKind.Lesson, Title = "EQ3", Unlocks = "EQ3",
            Inputs = ["A0", "A1", "A2", "B0", "B1", "B2"], Outputs = ["EQ"], Spec = Chips["EQ3"].Eval,
            Description = "EQ is 1 when the 3-bit numbers A and B are equal.\n\nTwo bits are equal when they are NOT different. Finish this and the contract board opens." },

        // ---------- Latches chapter: memory from gates wired in loops ----------
        new() { Id = "l-sr", Kind = LevelKind.Lesson, Chapter = "Latches", Title = "SR latch",
            Inputs = ["S", "R"], Outputs = ["Q"],
            Sequence = Run([1, 1], [1], [P("0100000100010000"), P("0001100000000110")], (v, s) => { long q = v[0] == 1 ? 1 : v[1] == 1 ? 0 : s; return ([(int)q], q); }),
            Description = "Every circuit so far forgot everything the moment its inputs changed. On this board, a wire may loop back into its own chain, and a loop can hold a bit.\n\nS (set) turns Q on, R (reset) turns it off, and when both are 0, Q keeps whatever it was. S and R are never 1 together.\n\nHint: two NOR gates, each one's output wired into the other's input." },
        new() { Id = "l-dlatch", Kind = LevelKind.Lesson, Chapter = "Latches", Title = "D latch",
            Inputs = ["D", "EN"], Outputs = ["Q"],
            Sequence = Run([1, 1], [1], [P("1101001101011100"), P("0110011000110001")], (v, s) => { long q = v[1] == 1 ? v[0] : s; return ([(int)q], q); }),
            Description = "An SR latch needs two buttons. A D latch takes the bit to store on one wire, D, and an enable, EN.\n\nWhile EN is 1, Q follows D. While EN is 0, Q keeps the last value it had.\n\nHint: build an SR latch, then set it when D and EN are 1 and reset it when D is 0 and EN is 1." },
        new() { Id = "l-flipflop", Kind = LevelKind.Lesson, Chapter = "Latches", Title = "Flip-flop", Unlocks = "REG",
            Inputs = ["D"], Outputs = ["Q"],
            Sequence = Run([1], [1], [P("0110100111010010")], (v, s) => ([(int)s], v[0])),
            Description = "This board runs on a clock. On every tick the logic settles and the outputs are read, then the clock pulses. The CLK part shows the clock: 0 while things settle, a short 1 on each tick.\n\nMake Q show what D was one tick ago.\n\nHint: two D latches in a row. The first is open while CLK is 0, the second while CLK is 1, so a bit can only move one step per tick. Finish this and the flip-flop becomes the REG part." },

        // ---------- Memory chapter: clocked circuits built from REG ----------
        new() { Id = "m-toggle", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "TOGGLE", Unlocks = "TOGGLE",
            Inputs = ["T"], Outputs = ["Q"],
            Sequence = Seq(["1101001110110100"], (i, s) => ([s == 1], s ^ (i[0] ? 1 : 0))),
            Description = "Q starts at 0. On every tick where T is 1, Q flips for the next tick. When T is 0 it keeps its value.\n\nHint: feed the REG's own output back into it, through a gate that flips it only when T is 1." },
        new() { Id = "m-hold", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "HOLD", Unlocks = "HOLD",
            Inputs = ["D", "LOAD"], Outputs = ["Q"],
            Sequence = Seq(["1011001101011100", "1000100010010001"], (i, s) => ([s == 1], i[1] ? (i[0] ? 1 : 0) : s)),
            Description = "A register that only listens when told to.\n\nOn a tick where LOAD is 1, store D. Otherwise keep the old value. Q shows what's stored.\n\nHint: a selector can choose between the old value and the new one." },
        new() { Id = "m-count", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "COUNT2", Unlocks = "COUNT2",
            Inputs = ["EN"], Outputs = ["Q0", "Q1"],
            Sequence = Seq(["1111011101111011"], (i, s) => ([(s & 1) == 1, (s & 2) == 2], i[0] ? (s + 1) & 3 : s)),
            Description = "Count clock ticks. Q1 Q0 is a 2-bit number that goes up by one on every tick where EN is 1, wrapping from 3 back to 0.\n\nHint: two REGs hold the count. Adding 1 is a job for a half adder." },

        // ---------- Registers chapter: whole numbers on buses (Buses, REG4 and MUX4 are the same as in ByteCPU) ----------
        new() { Id = "a-bus", Kind = LevelKind.Lesson, Chapter = "Registers", Title = "Buses",
            Inputs = ["A"], InputWidths = [4], Outputs = ["D", "C"], OutputWidths = [4, 1],
            Spec = i => [.. B4(N(i, 0, 4) << 1, 4), i[3]],
            Description = "From here on, numbers travel on buses: one thick wire carrying all 4 bits at once. Click a bus input to count it up, Ctrl + click to count down.\n\nSPLIT4 splits a bus into its four wires, B0 (worth 1) to B3 (worth 8). JOIN4 joins four wires into a bus. Both are free.\n\nDouble A: D = A × 2, wrapping past 15, and C is 1 when the doubled number needs a fifth bit.\n\nHint: doubling moves every bit one place up. You need no gates, only wires. A pin with nothing wired to it reads 0." },
        new() { Id = "r-reg4", Kind = LevelKind.Lesson, Chapter = "Registers", Title = "REG4", Unlocks = "REG4",
            Inputs = ["D", "LOAD"], InputWidths = [4, 1], Outputs = ["Q"], OutputWidths = [4],
            Sequence = Ticks(5, [21, 9, 3, 19, 12, 31, 0, 16, 10, 26, 6, 22, 17, 14, 24, 2],
                (i, s) => (B4(s, 4), i[4] ? N(i, 0, 4) : s)),
            Description = "A register holds a whole number. On a tick where LOAD is 1, store D. Otherwise keep what's there. Q shows the stored number.\n\nHint: it's four of the HOLD you built in the Memory chapter, side by side." },
        new() { Id = "u-mux4", Kind = LevelKind.Lesson, Chapter = "Registers", Title = "MUX4", Unlocks = "MUX4",
            Inputs = ["SEL", "A", "B"], InputWidths = [1, 4, 4], Outputs = ["O"], OutputWidths = [4], Spec = Chips["MUX4"].Eval,
            Cases = Cases(9, 20, 403, 0, 1, 30, 31, 480, 481, 330, 331),
            Description = "A selector for whole numbers: when SEL is 0, O is A. When SEL is 1, it's B.\n\nMemory is full of choices like this: which register to read, which value to store.\n\nHint: split A and B, use one MUX per bit, all sharing the same SEL, and join the results into O." },
        new() { Id = "r-file", Kind = LevelKind.Lesson, Chapter = "Registers", Title = "Register file",
            Inputs = ["D", "SEL", "WE"], InputWidths = [4, 1, 1], Outputs = ["Q"], OutputWidths = [4],
            Sequence = Run([4, 1, 1], [4],
                [[5, 9, 0, 0, 3, 0, 0, 12, 0, 0, 7, 0, 0, 15, 0, 0], P("0100101010011010"), P("1100100010010010")],
                (v, s) => ([W4(s, v[1])], v[2] == 1 ? Put(s, v[1], v[0]) : s)),
            Description = "Two registers, R0 and R1, behind one set of pins. SEL picks which one you're talking to.\n\nQ always shows the register SEL picks. On a tick where WE (write enable) is 1, D is stored into that register, and the other one keeps its value. Both start at 0.\n\nHint: two REG4s and a MUX4. Each register's LOAD is WE, but only when SEL points at it." },

        // ---------- Addresses chapter: picking one word out of many ----------
        new() { Id = "addr-dec", Kind = LevelKind.Lesson, Chapter = "Addresses", Title = "Decoder", Unlocks = "DEC2",
            Inputs = ["A0", "A1", "EN"], Outputs = ["Y0", "Y1", "Y2", "Y3"], Spec = Chips["DEC2"].Eval,
            Description = "Memory keeps its words at addresses: 0, 1, 2, 3 and so on. To write one word, exactly one of them has to listen.\n\nA decoder turns a 2-bit address A1 A0 into four select lines: the line Y numbered by the address is 1, the others 0. When EN is 0, all four stay 0.\n\nHint: Y3 is A1 AND A0 AND EN. The others need some of the address bits flipped." },
        new() { Id = "addr-cell", Kind = LevelKind.Lesson, Chapter = "Addresses", Title = "Memory cell",
            Inputs = ["D", "SEL", "WE"], Outputs = ["Q"],
            Sequence = Run([1, 1, 1], [1], [P("1100110101100110"), P("1101101101001101"), P("1001000100100010")],
                (v, s) => ([v[1] == 1 ? (int)s : 0], v[1] == 1 && v[2] == 1 ? v[0] : s)),
            Description = "A memory cell is one bit that sits on shared wires with lots of others, so it only reacts when it's picked.\n\nOn a tick where SEL and WE are both 1, store D. Q shows the stored bit while SEL is 1, and 0 otherwise, so the outputs of many cells can be joined with OR gates.\n\nHint: a HOLD for the bit, and an AND gate on the way out." },
        new() { Id = "addr-ram", Kind = LevelKind.Lesson, Chapter = "Addresses", Title = "RAM", Unlocks = "RAM16x4",
            Inputs = ["A0", "A1", "D", "WE"], InputWidths = [1, 1, 4, 1], Outputs = ["Q"], OutputWidths = [4],
            Sequence = Run([1, 1, 4, 1], [4],
                [P("0101001100100111011"), P("0011010110011101100"), [6, 11, 3, 9, 0, 0, 0, 0, 14, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0], P("1111000010001000000")],
                (v, s) => ([W4(s, v[0] | v[1] << 1)], v[3] == 1 ? Put(s, v[0] | v[1] << 1, v[2]) : s)),
            Description = "Random-access memory: four words of 4 bits, any of which you can read or write by its address A1 A0.\n\nQ always shows the word at the address. On a tick where WE is 1, D is written there. Every word starts at 0.\n\nHint: four REG4s hold the words. A decoder picks which one gets LOAD (with WE as its enable), and MUX4s pick which word comes out. Finish this and you get RAM16x4: the same thing with 16 words." },

        // ---------- Structures chapter: ROM, stacks, queues and a cache ----------
        new() { Id = "st-rom", Kind = LevelKind.Lesson, Chapter = "Structures", Title = "ROM",
            Inputs = ["A"], InputWidths = [4], Outputs = ["Q"], OutputWidths = [4], Spec = i => B4(Library.RomWord(PiDigits, N(i, 0, 4)), 4),
            Description = "Read-only memory holds words that never change: start-up code, fonts, tables. You set its contents when you build the board.\n\nQ is digit number A of π: 3, 1, 4, 1, 5, 9, 2, 6, 5, 3, 5, 8, 9, 7, 9, 3 for A = 0 to 15.\n\nHint: you could work out every bit with gates, or place a ROM16x4, double-click it and type the 16 digits." },
        new() { Id = "st-stack", Kind = LevelKind.Lesson, Chapter = "Structures", Title = "Stack",
            Inputs = ["D", "PUSH", "POP"], InputWidths = [4, 1, 1], Outputs = ["TOP"], OutputWidths = [4],
            Sequence = Run([4, 1, 1], [4],
                [[3, 8, 0, 0, 5, 1, 0, 0, 0, 0, 9, 0, 0, 0, 12, 7, 2, 4, 0, 0, 0, 0], P("1100110000100011110000"), P("0011001110010100000111")],
                (v, s) => ([W4(s, 0)], v[1] == 1 ? (s << 4 | (long)v[0]) & 0xFFFF : v[2] == 1 ? s >> 4 : s)),
            Description = "A stack is a pile of words: you can only add to the top or take from the top. The last one in is the first one out.\n\nPUSH puts D on top. POP takes the top word off, so the one under it shows again. TOP shows the word on top. The stack holds 4 words; a word pushed off the bottom is lost, and popping an empty stack gives 0. If PUSH and POP come together, PUSH wins.\n\nHint: four REG4s in a row. On a push, every word moves one place down; on a pop, one place up. A MUX4 in front of each register picks which neighbour it copies." },
        new() { Id = "st-queue", Kind = LevelKind.Lesson, Chapter = "Structures", Title = "Queue",
            Inputs = ["D", "PUSH", "POP"], InputWidths = [4, 1, 1], Outputs = ["FRONT"], OutputWidths = [4],
            Sequence = Run([4, 1, 1], [4],
                [[4, 9, 0, 2, 0, 0, 7, 11, 0, 0, 0, 13, 6, 0, 0, 1, 0, 0, 0, 0], P("11010011000110010000"), P("00101100111000111010")], Queue),
            Description = "A queue is a line: words leave in the order they came in, first in, first out.\n\nPUSH adds D at the back. POP removes the word at the front. FRONT shows the word at the front. It holds up to 4 words, and PUSH and POP may come together.\n\nHint: keep the words in four registers, and two counters as pointers: one says where the next word goes, the other where the front is. A decoder and the write pointer pick the register to fill; MUX4s and the read pointer pick FRONT." },
        new() { Id = "st-cache", Kind = LevelKind.Lesson, Chapter = "Structures", Title = "Cache",
            Inputs = ["A", "FILL"], InputWidths = [4, 1], Outputs = ["HIT"],
            Sequence = Run([4, 1], [1],
                [[5, 5, 5, 3, 5, 3, 3, 3, 12, 3, 12, 0, 0, 0, 12, 7], P("0100010001000100")],
                (v, s) => ([(s & 16) != 0 && v[0] == (s & 15) ? 1 : 0], v[1] == 1 ? v[0] | 16 : s)),
            Description = "Big memory is slow, so chips keep a small, fast copy of what they used last: a cache. Before reading the slow memory, they ask the cache whether it already has the address.\n\nThis cache remembers one address. On a tick where FILL is 1, it stores A. HIT is 1 when A is the address it holds. At the start it holds nothing, so there is no hit, not even for address 0.\n\nHint: a REG4 for the address, a HOLD that remembers that something was stored, and a 4-bit equality check." },

        // ---------- Contracts: devices that need to remember (none of them need more than the tutorial teaches) ----------
        // Right after the basics: plain logic that memory chips need around them.
        new() { Id = "parity-check", Kind = LevelKind.Contract, Budget = 20, Title = "Parity check",
            Client = "Datavault Storage", Contact = "Amir Nouri, storage", Payout = 150,
            Inputs = ["D0", "D1", "D2", "D3", "P"], Outputs = ["ERROR"],
            Spec = i => [i[0] ^ i[1] ^ i[2] ^ i[3] ^ i[4]],
            Description = "Every word in our memory is stored with a parity bit, so we can tell when a bit has flipped.\n\nWhen the word was written, P was set so that D0 to D3 and P together hold an even number of 1s. Raise ERROR when the word read back has an odd number of 1s." },
        new() { Id = "mem-map", Kind = LevelKind.Contract, Budget = 30, Title = "Memory map",
            Client = "Kestrel Computers", Contact = "Lea Fischer, board design", Payout = 200,
            Inputs = ["A0", "A1", "A2", "A3"], Outputs = ["ROM_CS", "RAM_CS", "IO_CS"],
            Spec = i => { int a = N(i, 0, 4); return [a < 4, a >= 4 && a < 12, a >= 12]; },
            Description = "Our little computer has 16 addresses, A3 A2 A1 A0, and three chips that share them.\n\nAddresses 0 to 3 belong to the ROM, 4 to 11 to the RAM, and 12 to 15 to the input and output ports. Turn on the chip select (CS) of whichever chip owns the address, and only that one." },
        new() { Id = "write-protect", Kind = LevelKind.Contract, Budget = 16, Title = "Write protect",
            Client = "Datavault Storage", Contact = "Amir Nouri, storage", Payout = 140,
            Inputs = ["WE", "LOCK", "A3"], Outputs = ["WRITE", "DENIED"],
            Spec = i => [i[0] && !(i[1] && i[2]), i[0] && i[1] && i[2]],
            Description = "The top half of our memory (A3 = 1) holds settings that must not be overwritten by accident.\n\nPass a write request WE through to WRITE, except when LOCK is on and the address is in the top half. Then block it and raise DENIED instead." },
        new() { Id = "missed-call", Kind = LevelKind.Contract, Budget = 10, Title = "Missed-call lamp",
            Client = "Porchlight", Contact = "Eli Hart, firmware", Payout = 160, Requires = ["l-sr"],
            Inputs = ["RING", "SEEN"], Outputs = ["LAMP"],
            Sequence = Run([1, 1], [1], [P("0100000011000100"), P("0000110000011000")], (v, s) => { long q = v[1] == 1 ? 0 : v[0] == 1 ? 1 : s; return ([(int)q], q); }),
            Description = "Our smart doorbell should tell people someone rang while they were out.\n\nWhen the bell RINGs, light the LAMP straight away and keep it lit, even after the ringing stops, until the owner presses SEEN. If both happen at once, SEEN wins." },
        new() { Id = "alarm", Kind = LevelKind.Contract, Budget = 16, Title = "Alarm panel",
            Client = "Hearth Security", Contact = "Noor Haddad, installer", Payout = 180, Requires = ["l-sr"],
            Inputs = ["ARM", "DISARM", "DOOR"], Outputs = ["ARMED", "SIREN"],
            Sequence = Run([1, 1, 1], [1, 1], [P("0100000001000000"), P("0000010000000110"), P("0011001001101100")],
                (v, s) => { long a = v[1] == 1 ? 0 : v[0] == 1 ? 1 : s; return ([(int)a, a == 1 && v[2] == 1 ? 1 : 0], a); }),
            Description = "A home alarm panel.\n\nPressing ARM arms the system and DISARM disarms it, right away; if both are pressed together, DISARM wins. ARMED shows whether it's armed. Sound the SIREN whenever the DOOR is open while the system is armed." },
        new() { Id = "push-lamp", Kind = LevelKind.Contract, Budget = 20, Title = "Push-button lamp",
            Client = "Lumo Lighting", Contact = "Ada Okafor, product", Payout = 260, MinCredits = 250, Requires = ["m-toggle"],
            Inputs = ["PRESS"], Outputs = ["LAMP"],
            Sequence = Run([1], [1], [P("0111001100011110")],
                (v, s) => { long lamp = s & 1, prev = s >> 1; return ([(int)lamp], (lamp ^ (v[0] == 1 && prev == 0 ? 1 : 0)) | (long)v[0] << 1); }),
            Description = "One button for our table lamp: press to turn it on, press again to turn it off.\n\nHolding the button down counts as one press. On the tick the button goes from released to PRESSed, the LAMP switches over from the next tick on. The lamp starts off." },
        new() { Id = "chime", Kind = LevelKind.Contract, Budget = 10, Title = "Doorbell chime",
            Client = "Porchlight", Contact = "Eli Hart, firmware", Payout = 240, MinCredits = 250, Requires = ["l-flipflop"],
            Inputs = ["PRESS"], Outputs = ["PULSE"],
            Sequence = Run([1], [1], [P("0111001101000111")], (v, s) => ([v[0] == 1 && s == 0 ? 1 : 0], v[0])),
            Description = "Holding the doorbell button rings it over and over. We only want one chime per press.\n\nSend a PULSE on the tick the button goes from released to PRESSed, and only on that tick." },
        new() { Id = "debounce", Kind = LevelKind.Contract, Budget = 20, Title = "Flipper debouncer",
            Client = "Arcadia Pinball", Contact = "Bea Lindqvist, cabinet hardware", Payout = 280, MinCredits = 250, Requires = ["l-flipflop"],
            Inputs = ["IN"], Outputs = ["OUT"],
            Sequence = Run([1], [1], [P("0101101111011100111110")], (v, s) => ([v[0] == 1 && s == 3 ? 1 : 0], (s << 1 | (long)v[0]) & 3)),
            Description = "Our flipper buttons chatter: one press flickers on and off for a moment before it settles.\n\nOnly pass a press through when it's real: OUT is 1 on a tick where IN is 1 and was also 1 on the two ticks before." },
        new() { Id = "replay", Kind = LevelKind.Contract, Budget = 80, Title = "Instant replay",
            Client = "Arena Displays", Contact = "Tomas Reiter, scoreboards", Payout = 340, MinCredits = 250, Requires = ["r-reg4"],
            Inputs = ["VAL"], InputWidths = [4], Outputs = ["LAST", "BEFORE"], OutputWidths = [4, 4],
            Sequence = Run([4], [4, 4], [[3, 7, 7, 12, 0, 5, 9, 9, 1, 15, 4, 0, 8, 2, 2, 6]], (v, s) => ([W4(s, 0), W4(s, 1)], (s << 4 | (long)v[0]) & 0xFF)),
            Description = "The stadium screen shows the speed of the last pitch and the one before.\n\nVAL is the reading on each tick. LAST shows what VAL was one tick ago, BEFORE what it was two ticks ago. Both start at 0." },
        new() { Id = "pattern-lock", Kind = LevelKind.Contract, Budget = 40, Title = "Knock lock",
            Client = "Hearth Security", Contact = "Noor Haddad, installer", Payout = 420, MinCredits = 700, Requires = ["l-flipflop"],
            Inputs = ["KNOCK"], Outputs = ["OPEN"],
            Sequence = Run([1], [1], [P("1011010110111010110110")],
                (v, s) => ([v[0] == 1 && (s & 1) == 1 && (s & 2) == 0 && (s & 4) == 4 ? 1 : 0], (s << 1 | (long)v[0]) & 7)),
            Description = "A secret knock opens the shed: knock, pause, knock, knock.\n\nEach tick, KNOCK says whether there was a knock. OPEN on a tick where the last four ticks, this one included, went 1, 0, 1, 1 (oldest first)." },
        new() { Id = "lift", Kind = LevelKind.Contract, Budget = 45, Title = "Lift call lamps",
            Client = "Vertica Lifts", Contact = "Ruth Mbeki, controls", Payout = 450, MinCredits = 700, Requires = ["m-hold"],
            Inputs = ["CALL0", "CALL1", "CALL2", "AT0", "AT1", "AT2"], Outputs = ["LAMP0", "LAMP1", "LAMP2"],
            Sequence = Run([1, 1, 1, 1, 1, 1], [1, 1, 1],
                [P("0100000010000000"), P("0001000000010000"), P("0000010000000100"), P("0000001000000010"), P("0000000100100000"), P("0100000000001000")],
                (v, s) =>
                {
                    long next = 0;
                    for (int k = 0; k < 3; k++)
                        if (v[3 + k] == 0 && (v[k] == 1 || (s >> k & 1) == 1)) next |= 1L << k;
                    return ([(int)s & 1, (int)(s >> 1) & 1, (int)(s >> 2) & 1], next);
                }),
            Description = "Every floor has a call button with a lamp in it.\n\nPressing CALL on a floor lights that floor's LAMP from the next tick on, and it stays lit until the lift arrives there (AT). The lamp goes out from the tick after the lift arrives. If someone calls on the floor where the lift is arriving, the lamp stays out." },
        new() { Id = "car-park", Kind = LevelKind.Contract, Budget = 70, Title = "Car park sign",
            Client = "ParkWise", Contact = "Jonas Berg, operations", Payout = 520, MinCredits = 700, Requires = ["m-count"],
            Inputs = ["ENTER", "LEAVE"], Outputs = ["FULL", "EMPTY"],
            Sequence = Run([1, 1], [1, 1], [P("1101100011101000"), P("0000110110010111")],
                (v, s) => ([s == 3 ? 1 : 0, s == 0 ? 1 : 0], v[0] == 1 && v[1] == 0 ? Math.Min(s + 1, 3) : v[1] == 1 && v[0] == 0 ? Math.Max(s - 1, 0) : s)),
            Description = "Our smallest car park has 3 spaces and a sign at the gate.\n\nCount the cars: ENTER adds one and LEAVE takes one away. The count can't go above 3 or below 0, and if both happen on the same tick it stays the same. Light FULL at 3 cars and EMPTY at 0. The count starts at 0." },
        new() { Id = "code-lock", Kind = LevelKind.Contract, Budget = 90, Title = "Code lock",
            Client = "Hearth Security", Contact = "Noor Haddad, installer", Payout = 600, MinCredits = 700, Requires = ["r-reg4"],
            Inputs = ["KEY", "SET", "ENTER"], InputWidths = [4, 1, 1], Outputs = ["OPEN"],
            Sequence = Run([4, 1, 1], [1], [[0, 9, 9, 4, 9, 13, 6, 13, 6, 6, 0, 13], P("010000100000"), P("101110011111")],
                (v, s) => ([v[2] == 1 && v[0] == s ? 1 : 0], v[1] == 1 ? v[0] : s)),
            Description = "A lock with a code the owner can change.\n\nOn a tick where SET is 1, store KEY as the new code. OPEN on a tick where ENTER is 1 and KEY matches the stored code. The code starts as 0." },
        new() { Id = "high-score", Kind = LevelKind.Contract, Budget = 110, Title = "High-score keeper",
            Client = "Arcadia Pinball", Contact = "Bea Lindqvist, cabinet hardware", Payout = 650, MinCredits = 700, Requires = ["r-reg4"],
            Inputs = ["SCORE", "DONE"], InputWidths = [4, 1], Outputs = ["BEST"], OutputWidths = [4],
            Sequence = Run([4, 1], [4], [[5, 5, 3, 3, 9, 9, 9, 12, 2, 15, 15, 7, 0, 14, 1], P("010100101101101")],
                (v, s) => ([(int)s], v[1] == 1 && v[0] > s ? v[0] : s)),
            Description = "Each table keeps the best score of the day.\n\nWhen a game ends, DONE is 1 and SCORE holds its score. If it beats the best so far, it becomes the new best from the next tick. BEST shows the best score, and starts at 0." },
        new() { Id = "sold-out", Kind = LevelKind.Contract, Budget = 90, Title = "Sold-out lights",
            Client = "CoinOp Vending", Contact = "Sal Moreno, owner", Payout = 700, MinCredits = 700, Requires = ["addr-dec"],
            Inputs = ["A0", "A1", "SOLD", "REFILL"], Outputs = ["EMPTY"],
            Sequence = Run([1, 1, 1, 1], [1],
                [P("01010101100110100101"), P("00110011101100001111"), P("10001000010100000000"), P("00000000000010000000")],
                (v, s) => { int a = v[0] | v[1] << 1; return ([(int)(s >> a) & 1], v[3] == 1 ? 0 : v[2] == 1 ? s | 1L << a : s); }),
            Description = "Our machines have four slots, numbered 0 to 3 by A1 A0.\n\nWhen the last item in a slot sells, SOLD comes with that slot's number: mark it empty from the next tick on. EMPTY shows the mark of the slot A1 A0 points at. REFILL clears every mark, and wins if it comes with SOLD." },
        new() { Id = "presets", Kind = LevelKind.Contract, Budget = 300, Title = "Radio presets",
            Client = "Skyline Audio", Contact = "Mei Lin, car audio", Payout = 1000, MinCredits = 1400, Requires = ["addr-ram"],
            Inputs = ["P0", "P1", "FREQ", "STORE"], InputWidths = [1, 1, 4, 1], Outputs = ["TUNE"], OutputWidths = [4],
            Sequence = Run([1, 1, 4, 1], [4],
                [P("0101011010001110"), P("0011011100111101"), [7, 2, 0, 11, 0, 0, 5, 0, 0, 0, 9, 0, 0, 0, 0, 0], P("1101001000100000")],
                (v, s) => ([W4(s, v[0] | v[1] << 1)], v[3] == 1 ? Put(s, v[0] | v[1] << 1, v[2]) : s)),
            Description = "Four preset buttons for our car radio.\n\nP1 P0 is the preset button that's held. TUNE shows the station saved on it. Holding it while STORE is 1 saves FREQ there. Every preset starts at 0." },
        new() { Id = "lap-log", Kind = LevelKind.Contract, Budget = 420, Title = "Lap time log",
            Client = "Velo Track", Contact = "Carla Ruiz, timing", Payout = 1200, MinCredits = 1400, Requires = ["addr-ram"],
            Inputs = ["LAP", "LOG", "READ"], InputWidths = [4, 1, 4], Outputs = ["Q"], OutputWidths = [4],
            Sequence = Run([4, 1, 4], [4],
                [[9, 11, 0, 8, 0, 0, 0, 12, 10, 0, 0, 0, 7, 0, 0, 0, 0, 13, 0, 0], P("11010001100010000100"), [0, 0, 0, 0, 1, 2, 0, 0, 0, 3, 4, 5, 0, 6, 9, 0, 1, 0, 7, 6]], LapLog()),
            Description = "The track logs every lap time for the coaches.\n\nOn a tick where LOG is 1, LAP is written at the next free place in the log: place 0, then 1, 2 and so on, back to 0 after 15. On other ticks, Q shows the time at place READ. While logging, Q shows what was at the place being written, before the new time goes in.\n\nHint: one RAM16x4. A counter makes the write address, and a MUX4 picks the address the RAM sees." },
        new() { Id = "calendar", Kind = LevelKind.Contract, Budget = 120, Title = "Calendar chip",
            Client = "Tick Tock Clocks", Contact = "Otto Lang, watchmaker", Payout = 900, MinCredits = 1400, Requires = ["st-rom"],
            Inputs = ["MONTH"], InputWidths = [4], Outputs = ["EXTRA"], OutputWidths = [4], Spec = i => B4(MonthExtra[N(i, 0, 4)], 4),
            Description = "Our watch needs to know how long each month is.\n\nMONTH is 1 for January up to 12 for December. EXTRA is how many days the month has beyond 28: 3 for January, 0 for February (we skip leap years), 3 for March, 2 for April, and so on. For 0, 13, 14 and 15, EXTRA is 0." },
        new() { Id = "undo", Kind = LevelKind.Contract, Budget = 260, Title = "Undo history",
            Client = "Pixel Paint", Contact = "Hana Sato, apps", Payout = 1000, MinCredits = 1400, Requires = ["st-stack"],
            Inputs = ["VAL", "SAVE", "UNDO"], InputWidths = [4, 1, 1], Outputs = ["OUT", "CAN_UNDO"], OutputWidths = [4, 1],
            Sequence = Run([4, 1, 1], [4, 1],
                [[2, 5, 0, 0, 0, 0, 9, 3, 0, 8, 1, 6, 0, 0, 0, 0, 0, 0], P("110000111011100000"), P("001111000100011111")], Undo),
            Description = "Our drawing app needs an undo button for its brush size.\n\nSAVE remembers VAL on top of the history. UNDO goes back one step. OUT shows the last value remembered, and CAN_UNDO is 1 while there's anything to undo. The history keeps the last 4 values; older ones are forgotten. If SAVE and UNDO come together, SAVE wins." },

        // Bitsy Robotics: the robot from ByteGPU and ByteCPU needs a memory.
        new() { Id = "b-bump", Kind = LevelKind.Contract, Budget = 20, Story = true, Title = "Bump flags",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 220, Requires = ["l-sr"],
            Inputs = ["HIT_L", "HIT_R", "RESET"], Outputs = ["WARN_L", "WARN_R"],
            Sequence = Run([1, 1, 1], [1, 1], [P("0100000010000100"), P("0001000000100100"), P("0000011000000011")],
                (v, s) =>
                {
                    long l = v[2] == 1 ? 0 : v[0] == 1 ? 1 : s & 1, r = v[2] == 1 ? 0 : v[1] == 1 ? 1 : s >> 1;
                    return ([(int)l, (int)r], l | r << 1);
                }),
            Description = "Remember us? Bitsy, our parcel robot, now drives through busy offices, and customers want to know when it bumps into things.\n\nWhen the left bumper is HIT, light WARN_L straight away and keep it lit until someone presses RESET. Same for the right side. RESET clears both and wins if it comes together with a hit." },
        new() { Id = "b-trail", Kind = LevelKind.Contract, Budget = 40, Story = true, Title = "Bump log",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 380, MinCredits = 250, Requires = ["b-bump", "a-bus"],
            Inputs = ["HIT"], Outputs = ["LOG"], OutputWidths = [4],
            Sequence = Run([1], [4], [P("1001101000110010")], (v, s) => ([(int)s], (s << 1 | (long)v[0]) & 15)),
            Description = "The service team wants the last few seconds before a bump.\n\nEvery tick, shift HIT into LOG: the newest reading becomes bit 0, the reading before it bit 1, and so on, up to 4 readings. LOG shows the readings up to the last tick, so this tick's HIT appears on the next one. It starts at 0." },
        new() { Id = "b-route", Kind = LevelKind.Contract, Budget = 320, Story = true, Title = "Route memory",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 900, MinCredits = 700, Requires = ["b-trail", "addr-ram"],
            Inputs = ["STEP", "TURN", "REC"], InputWidths = [4, 4, 1], Outputs = ["DIR"], OutputWidths = [4],
            Sequence = Run([4, 4, 1], [4],
                [[0, 1, 2, 3, 0, 1, 2, 3, 9, 15, 9, 15, 4], [2, 6, 1, 0, 0, 0, 0, 0, 13, 7, 0, 0, 0], P("1110000011000")],
                (v, s) => ([W4(s, v[0])], v[2] == 1 ? Put(s, v[0], v[1]) : s)),
            Description = "Customers want Bitsy to learn new routes by being shown once.\n\nA route has 16 steps, numbered by STEP. While Bitsy is being shown the way, REC is 1 and TURN is the direction to take at that step: store it. When it drives on its own, DIR shows the direction stored for STEP. Every step starts at 0." },
        new() { Id = "b-parcels", Kind = LevelKind.Contract, Budget = 300, Story = true, Title = "Parcel queue",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 1200, MinCredits = 1400, Requires = ["b-route", "st-queue"],
            Inputs = ["ROOM", "LOAD", "DROP"], InputWidths = [4, 1, 1], Outputs = ["NEXT", "EMPTY"], OutputWidths = [4, 1],
            Sequence = Run([4, 1, 1], [4, 1],
                [[3, 8, 0, 0, 0, 12, 0, 5, 0, 0, 0, 2, 0, 0, 0, 0], P("1100010100010000"), P("0011101001101010")], Parcels),
            Description = "Bitsy 3 goes into production next month, and it carries up to 3 parcels at once.\n\nLOAD puts a parcel in, with ROOM saying where it goes. DROP delivers the parcel that's been on board longest. NEXT shows the room of that parcel, or 0 when Bitsy is EMPTY. LOAD and DROP may come together." },

        // Cellar Memory: two founders building memory chips in a wine cellar, up to their first cache module.
        new() { Id = "c-latch", Kind = LevelKind.Contract, Budget = 60, Story = true, Title = "Quad latch",
            Client = "Cellar Memory", Contact = "Ines Varga, co-founder", Payout = 420, MinCredits = 250, Requires = ["l-dlatch", "a-bus"],
            Inputs = ["D", "EN"], InputWidths = [4, 1], Outputs = ["Q"], OutputWidths = [4],
            Sequence = Run([4, 1], [4], [[3, 9, 9, 6, 6, 12, 1, 1, 15, 0, 7, 7, 2, 2], P("10010010100110")],
                (v, s) => { long q = v[1] == 1 ? v[0] : s; return ([(int)q], q); }),
            Description = "Theo and I make memory chips in my grandmother's wine cellar. Our first product needs a design: four latches in one package.\n\nWhile EN is 1, Q follows D. While EN is 0, Q holds the last number it had. Q starts at 0." },
        new() { Id = "c-register", Kind = LevelKind.Contract, Budget = 60, Story = true, Title = "Register chip",
            Client = "Cellar Memory", Contact = "Ines Varga, co-founder", Payout = 600, MinCredits = 700, Requires = ["c-latch", "r-reg4"],
            Inputs = ["D", "LOAD", "CLR"], InputWidths = [4, 1, 1], Outputs = ["Q"], OutputWidths = [4],
            Sequence = Run([4, 1, 1], [4], [[6, 0, 13, 0, 0, 4, 4, 0, 9, 0, 11, 0], P("101001101010"), P("000100010011")],
                (v, s) => ([(int)s], v[2] == 1 ? 0 : v[1] == 1 ? v[0] : s)),
            Description = "The quad latch sold out at the electronics fair. Customers now ask for a clocked register.\n\nOn a tick where LOAD is 1, store D. On a tick where CLR is 1, clear it to 0 instead; CLR wins over LOAD. Q shows the stored number." },
        new() { Id = "c-select", Kind = LevelKind.Contract, Budget = 30, Story = true, Title = "Bank select",
            Client = "Cellar Memory", Contact = "Ines Varga, co-founder", Payout = 550, MinCredits = 700, Requires = ["c-register", "addr-dec"],
            Inputs = ["A", "EN"], InputWidths = [4, 1], Outputs = ["CS0", "CS1", "CS2", "CS3"],
            Spec = i => { int bank = N(i, 2, 2); return [i[4] && bank == 0, i[4] && bank == 1, i[4] && bank == 2, i[4] && bank == 3]; },
            Description = "Our boards will carry four memory banks, and the address picks the bank.\n\nThe top two bits of A (A3 and A2) say which bank: turn on that bank's chip select CS, and only while EN is 1. The low two bits don't matter here." },
        new() { Id = "c-sram", Kind = LevelKind.Contract, Budget = 330, Story = true, Title = "SRAM bank",
            Client = "Cellar Memory", Contact = "Ines Varga, co-founder", Payout = 1100, MinCredits = 1400, Requires = ["c-select", "addr-ram"],
            Inputs = ["A", "D", "WE", "OE"], InputWidths = [4, 4, 1, 1], Outputs = ["Q"], OutputWidths = [4],
            Sequence = Run([4, 4, 1, 1], [4],
                [[2, 7, 2, 7, 2, 0, 7, 11, 11, 11, 3, 3], [5, 14, 0, 0, 0, 0, 9, 6, 0, 0, 0, 0], P("110000101000"), P("001110110110")],
                (v, s) => ([v[3] == 1 ? W4(s, v[0]) : 0], v[2] == 1 ? Put(s, v[0], v[1]) : s)),
            Description = "Our first memory bank: 16 words of 4 bits.\n\nQ shows the word at address A, but only while OE (output enable) is 1; otherwise Q is 0, so several banks can share the wires. On a tick where WE is 1, D is written to address A, whatever OE is." },
        new() { Id = "c-boot", Kind = LevelKind.Contract, Budget = 170, Story = true, Title = "Boot ROM",
            Client = "Cellar Memory", Contact = "Ines Varga, co-founder", Payout = 1300, MinCredits = 1400, Requires = ["c-sram", "st-rom"],
            Inputs = ["RUN"], Outputs = ["CODE"], OutputWidths = [4],
            Sequence = Run([1], [4], [P("11111111101111111111")], (v, s) => ([Library.RomWord(BootCode, (int)s)], v[0] == 1 ? (s + 1) & 15 : s)),
            Description = "A computer maker wants our banks, but their board needs a boot ROM that plays its start-up code, one word per tick.\n\nThe code is 1 B A D B 0 0 2 C 0 F F E E 4 2 (16 hex words). CODE shows word 0 at the start. On every tick where RUN is 1, move on to the next word, and wrap back to word 0 after word 15.\n\nHint: a 4-bit counter for the address and a ROM16x4 for the code." },
        new() { Id = "c-stack", Kind = LevelKind.Contract, Budget = 260, Story = true, Title = "Calculator stack",
            Client = "Cellar Memory", Contact = "Ines Varga, co-founder", Payout = 1300, MinCredits = 1400, Requires = ["c-boot", "st-stack"],
            Inputs = ["D", "PUSH", "POP"], InputWidths = [4, 1, 1], Outputs = ["X", "Y"], OutputWidths = [4, 4],
            Sequence = Run([4, 1, 1], [4, 4],
                [[4, 9, 0, 6, 2, 0, 0, 0, 0, 11, 3, 0, 0, 0], P("11011000011000"), P("00100111100111")],
                (v, s) => ([W4(s, 0), W4(s, 1)], v[1] == 1 ? (s << 4 | (long)v[0]) & 0xFFFF : v[2] == 1 ? s >> 4 : s)),
            Description = "A pocket calculator maker needs a stack chip. Their calculators work on the top two numbers of the stack.\n\nPUSH puts D on top; POP takes the top number off. X shows the top number and Y the one under it. The stack holds 4 numbers, popping an empty stack gives 0, and PUSH wins over POP." },
        new() { Id = "c-cache", Kind = LevelKind.Contract, Budget = 220, Story = true, Finale = true, Title = "Cache module",
            Client = "Cellar Memory", Contact = "Ines Varga, co-founder", Payout = 2500, MinCredits = 1400, Requires = ["c-stack", "st-cache"],
            Inputs = ["A", "D", "FILL"], InputWidths = [4, 4, 1], Outputs = ["HIT", "Q"], OutputWidths = [1, 4],
            Sequence = Run([4, 4, 1], [1, 4],
                [[6, 6, 6, 7, 7, 7, 14, 14, 6, 14, 15, 7, 1, 1], [0, 9, 0, 0, 3, 0, 0, 12, 0, 0, 0, 0, 5, 0], P("01001001000010")], Cache),
            Description = "The big one: a cache that makes our memory fast enough for real computers. If this works, it goes into production.\n\nThe cache has two lines. A0 picks the line, and the other three bits, A3 A2 A1, are the tag. On a tick where FILL is 1, the line A0 picks stores the tag and the word D. HIT is 1 when that line holds something and its tag matches A's. Q shows the stored word on a hit, and 0 otherwise. Both lines start empty." },
        new() { Id = "sandbox", Kind = LevelKind.Sandbox, Title = "Sandbox",
            Inputs = ["IN0", "IN1", "IN2", "IN3"], Outputs = ["OUT0", "OUT1", "OUT2", "OUT3"],
            Description = "Free build with every chip you've unlocked. No tests: click inputs to toggle them and watch the signals flow." },
    ];

    public static int InCount(Node n) => n.Type switch
    {
        "IN" => 0,
        "OUT" => 1,
        _ => Chips[n.Type].Inputs.Length,
    };

    public static int OutCount(Node n) => n.Type switch
    {
        "IN" => 1,
        "OUT" => 0,
        _ => Chips[n.Type].Outputs.Length,
    };

    /// <summary>Parts the player may use in a level: NAND plus everything unlocked by other solved levels.</summary>
    public static List<string> Available(Level level, ISet<string> completed)
    {
        var list = new List<string> { "NAND" };
        // Memory comes after the basics: in the later chapters, contracts, the sandbox and the workshop. REG
        // itself is unlocked by the Flip-flop lesson, like any other part.
        bool memory = Career.TutorialDone(completed) &&
            (level.Kind == LevelKind.Lesson && level.Chapter != "Basics" || level.Kind is LevelKind.Contract or LevelKind.Sandbox or LevelKind.Workshop);
        // Buses: where chips with bus pins get built and tried out, and on any level with bus terminals.
        if (level.HasBuses || Career.TutorialDone(completed) && level.Kind is LevelKind.Sandbox or LevelKind.Workshop)
            list.AddRange(["SPLIT4", "JOIN4"]);
        if (memory) list.Add("HIGH");
        // The bare clock signal, for latches built from gates: only where loops are allowed.
        if (memory && (level.IsSequential || level.IsSandbox)) list.Add("CLK");
        // ROM isn't built from gates: it comes with the Structures chapter.
        if (level.Kind == LevelKind.Lesson && level.Chapter == "Structures"
            || completed.Contains("st-rom") && level.Kind is LevelKind.Contract or LevelKind.Sandbox or LevelKind.Workshop)
            list.Add(Rom);
        foreach (var l in Levels)
            if (l.Unlocks is { } u && completed.Contains(l.Id) && u != level.Unlocks)
                list.Add(u);
        if (!memory) list.RemoveAll(p => Chips[p].IsStateful);
        return list;
    }

    public static CircuitData NewCircuit(Level level)
    {
        var c = new CircuitData();
        double inTop = 48, outTop = 48 + (level.Inputs.Length - level.Outputs.Length) * 36;
        for (int i = 0; i < level.Inputs.Length; i++) c.Add("IN", 0, inTop + i * 72, i);
        for (int i = 0; i < level.Outputs.Length; i++) c.Add("OUT", 528, Math.Max(48, outTop) + i * 72, i);
        return c;
    }

    /// <summary>Checks that a saved circuit still matches the level definition.</summary>
    public static bool IsValid(CircuitData c, Level level)
    {
        if (c.Nodes.Any(n => !n.IsIO && !Chips.ContainsKey(n.Type))) return false;
        var ins = c.Nodes.Where(n => n.Type == "IN").Select(n => n.Index).Order().ToList();
        var outs = c.Nodes.Where(n => n.Type == "OUT").Select(n => n.Index).Order().ToList();
        return ins.SequenceEqual(Enumerable.Range(0, level.Inputs.Length))
            && outs.SequenceEqual(Enumerable.Range(0, level.Outputs.Length));
    }
}
