namespace ByteMemory.Sim;

/// <summary>
/// Evaluates a circuit for one set of input values. Memory parts output their stored state,
/// which comes from <c>state</c>; <see cref="NextState"/> works out what they store on the next tick.
/// </summary>
/// <remarks>
/// On clocked boards (and the sandbox) gates may also be wired in loops, so latches and flip-flops can be
/// built from NANDs. The loop is settled by evaluating it again and again until nothing changes; the values
/// a loop holds are kept in <c>state</c> under the gate's node id, like a memory part's bits. The CLK part is
/// 0 while the logic settles and the outputs are read, then pulses to 1 and back inside <see cref="NextState"/>.
/// </remarks>
public sealed class Evaluator
{
    /// <summary>Passes over a loop before giving up on it settling (it oscillates).</summary>
    const int MaxPasses = 64;

    readonly CircuitData circuit;
    readonly Level level;
    readonly Dictionary<int, Node> byId;
    readonly Dictionary<(int node, int pin), (int node, int pin)> source = [];
    readonly Dictionary<int, ulong[]> memo = [];
    readonly HashSet<int> visiting = [];
    readonly MemoryState state;
    /// <summary>The board inside each live chip, evaluated with that chip's memory.</summary>
    readonly Dictionary<int, Evaluator> inner = [];
    /// <summary>What every gate in a loop held when this evaluation started.</summary>
    readonly Dictionary<int, ulong[]> held = [];
    /// <summary>The previous pass's outputs, read where a loop closes on itself.</summary>
    Dictionary<int, ulong[]> previous = [];
    bool[] inputs = [];
    bool clock, loopHit;

    /// <summary>A trace loops back on itself where that isn't allowed, or a loop never settles.</summary>
    public bool HasCycle { get; private set; }
    /// <summary>Gates may be wired in loops on this board (clocked levels and the sandbox).</summary>
    public bool LoopsAllowed { get; }
    /// <summary>The board has a loop through plain gates (after <see cref="Run"/>).</summary>
    public bool HasLoops { get; private set; }
    /// <summary>
    /// Output pin values of every evaluated node (after <see cref="Run"/>): one number per pin, holding all
    /// of a bus pin's bits.
    /// </summary>
    public IReadOnlyDictionary<int, ulong[]> Values => memo;

    public Evaluator(CircuitData circuit, Level level, MemoryState? state = null)
    {
        this.circuit = circuit;
        this.level = level;
        this.state = state ?? new MemoryState();
        LoopsAllowed = level.IsSequential || level.IsSandbox;
        byId = circuit.Nodes.ToDictionary(n => n.Id);
        foreach (var w in circuit.Wires)
            if (byId.ContainsKey(w.FromNode) && byId.ContainsKey(w.ToNode))
                source[(w.ToNode, w.ToPin)] = (w.FromNode, w.FromPin);
        if (LoopsAllowed)
            foreach (var n in circuit.Nodes)
                if (IsGate(n) && this.state.TryGetValue(n.Id, out var bits))
                    held[n.Id] = Split(Unpack(bits, Library.Chips[n.Type].OutBits), Library.Chips[n.Type], output: true);
    }

    /// <summary>Runs the board for one set of input bits (flat, see <see cref="Level.InputBits"/>) and returns the output bits.</summary>
    public bool[] Run(bool[] inputValues, bool evaluateAll = false)
    {
        inputs = inputValues;
        clock = false;
        previous = new Dictionary<int, ulong[]>(held);
        HasLoops = false;
        return Settle(evaluateAll);
    }

    /// <summary>Evaluates the board, going round its loops until every value stays put.</summary>
    bool[] Settle(bool evaluateAll)
    {
        for (int pass = 0; ; pass++)
        {
            memo.Clear();
            loopHit = false;
            var result = new bool[level.OutputBits];
            foreach (var n in circuit.Nodes)
                if (n.Type == "OUT" && n.Index < level.Outputs.Length)
                    Bits.Set(result, level.OutOffset(n.Index), level.OutWidth(n.Index), InputValue(n.Id, 0));
            if (evaluateAll || LoopsAllowed)
                foreach (var n in circuit.Nodes)
                    if (n.Type != "OUT") Outputs(n.Id);

            if (!loopHit) return result;
            HasLoops = true;
            // Feedback loop: not allowed in the combinational puzzles.
            if (!LoopsAllowed)
            {
                HasCycle = true;
                return result;
            }
            if (Settled()) return result;
            if (pass == MaxPasses)
            {
                HasCycle = true; // it keeps flipping, like a NOT wired to itself
                return result;
            }
            previous = new Dictionary<int, ulong[]>(memo);
        }
    }

    bool Settled()
    {
        foreach (var (id, v) in memo)
        {
            var p = previous.TryGetValue(id, out var x) ? x : null;
            for (int i = 0; i < v.Length; i++)
                if (v[i] != (p is not null && i < p.Length ? p[i] : 0)) return false;
        }
        return true;
    }

    /// <summary>How many bits a pin carries: an IN terminal's output, an OUT terminal's input, or a chip pin.</summary>
    public static int PinWidth(Node n, int pin, bool output, Level level) => n.Type switch
    {
        "IN" => n.Index < level.Inputs.Length ? level.InWidth(n.Index) : 1,
        "OUT" => n.Index < level.Outputs.Length ? level.OutWidth(n.Index) : 1,
        _ when Library.Chips.TryGetValue(n.Type, out var spec) => output ? spec.OutWidth(pin) : spec.InWidth(pin),
        _ => 1,
    };

    /// <summary>The value arriving at an input pin (all its bits), 0 when nothing is wired to it.</summary>
    public ulong InputValue(int nodeId, int pin) =>
        source.TryGetValue((nodeId, pin), out var s) && Outputs(s.node) is var o && s.pin < o.Length
            ? o[s.pin] & Bits.Mask(PinWidth(byId[nodeId], pin, false, level))
            : 0;

    /// <summary>A chip's inputs as flat bits, reading only the pins in <paramref name="pins"/> (all when null).</summary>
    bool[] ReadInputs(int id, ChipSpec spec, IEnumerable<int>? pins = null)
    {
        var ins = new bool[spec.InBits];
        foreach (int p in pins ?? Enumerable.Range(0, spec.Inputs.Length))
            Bits.Set(ins, spec.InOffset(p), spec.InWidth(p), InputValue(id, p));
        return ins;
    }

    /// <summary>Flat output bits grouped into one number per pin.</summary>
    static ulong[] Split(bool[] flat, ChipSpec spec, bool output)
    {
        int count = output ? spec.Outputs.Length : spec.Inputs.Length;
        var v = new ulong[count];
        for (int p = 0; p < count; p++)
            v[p] = output ? Bits.Get(flat, spec.OutOffset(p), spec.OutWidth(p)) : Bits.Get(flat, spec.InOffset(p), spec.InWidth(p));
        return v;
    }

    /// <summary>Per-pin output values back to flat bits.</summary>
    static bool[] Join(ulong[] pins, ChipSpec spec)
    {
        var flat = new bool[spec.OutBits];
        for (int p = 0; p < pins.Length && p < spec.Outputs.Length; p++) Bits.Set(flat, spec.OutOffset(p), spec.OutWidth(p), pins[p]);
        return flat;
    }

    ulong[] Outputs(int id)
    {
        if (memo.TryGetValue(id, out var cached)) return cached;
        var node = byId[id];
        if (!visiting.Add(id))
        {
            // The trace loops back here: use what this part showed on the previous pass.
            loopHit = true;
            return previous.TryGetValue(id, out var p) ? p : new ulong[Library.OutCount(node)];
        }

        ulong[] outs;
        if (node.Type == "IN")
            outs = node.Index < level.Inputs.Length ? [Bits.Get(inputs, level.InOffset(node.Index), level.InWidth(node.Index))] : [0];
        else if (node.Type == "OUT")
            outs = [];
        else if (node.Type == "CLK")
            outs = [clock ? 1UL : 0];
        else if (node.Type == Library.Rom)
            outs = [(ulong)Library.RomWord(node.Data, (int)InputValue(id, 0))];
        else if (Library.Chips[node.Type] is { Inside: not null } live)
            // A live chip: run its board on the inputs that reach its outputs right away, as for a chip with a table.
            outs = Split(Inside(id, live).Run(ReadInputs(id, live, DirectPins(live))), live, output: true);
        else if (Library.Chips[node.Type] is { IsStateful: true } mem)
        {
            long bits = state.TryGetValue(id, out var v) ? v : 0;
            if (mem.StateEval is { } eval)
            {
                // A custom chip with memory: only the inputs that reach its outputs right away are read now,
                // so a loop through its memory is allowed, just like a loop through a REG.
                outs = Split(eval(ReadInputs(id, mem, DirectPins(mem)), bits), mem, output: true);
            }
            else
            {
                // A memory part shows what it stored on the last tick; it doesn't look at its inputs now.
                outs = Split(Unpack(bits, mem.OutBits), mem, output: true);
            }
        }
        else
        {
            var spec = Library.Chips[node.Type];
            outs = Split(spec.Eval(ReadInputs(id, spec)), spec, output: true);
        }

        visiting.Remove(id);
        memo[id] = outs;
        return outs;
    }

    /// <summary>Input pins holding at least one of a chip's <see cref="ChipSpec.DirectInputs"/>.</summary>
    static IEnumerable<int> DirectPins(ChipSpec spec) =>
        Enumerable.Range(0, spec.Inputs.Length)
            .Where(p => spec.DirectInputs.Any(b => b >= spec.InOffset(p) && b < spec.InOffset(p) + spec.InWidth(p)));

    Evaluator Inside(int id, ChipSpec spec)
    {
        if (!inner.TryGetValue(id, out var ev))
            inner[id] = ev = new Evaluator(spec.Inside!.Value.Board, spec.Inside.Value.Level, state.Inner.GetValueOrDefault(id));
        return ev;
    }

    /// <summary>
    /// What every memory part stores on the next clock tick (call after <see cref="Run"/>). Boards with loops
    /// also get the clock pulse: CLK goes to 1, everything settles, CLK drops back to 0 and settles again,
    /// and what the loops then hold is kept for the next tick.
    /// </summary>
    public MemoryState NextState()
    {
        var next = new MemoryState();
        foreach (var n in circuit.Nodes)
        {
            if (n.IsIO || !Library.Chips.TryGetValue(n.Type, out var spec) || !spec.IsStateful) continue;
            if (spec.Inside is not null)
            {
                var ev = Inside(n.Id, spec);
                ev.Run(ReadInputs(n.Id, spec));
                next.Inner[n.Id] = ev.NextState();
                continue;
            }
            next[n.Id] = spec.Next!(ReadInputs(n.Id, spec), state.TryGetValue(n.Id, out var v) ? v : 0) & (long)Bits.Mask(spec.StateBits);
        }
        if (LoopsAllowed && HasLoops && !HasCycle)
        {
            previous = new Dictionary<int, ulong[]>(memo);
            clock = true;
            Settle(false);
            previous = new Dictionary<int, ulong[]>(memo);
            clock = false;
            Settle(false);
            foreach (var (id, v) in memo)
                if (IsGate(byId[id])) next[id] = Pack(Join(v, Library.Chips[byId[id].Type]));
        }
        return next;
    }

    /// <summary>
    /// The stored state with what the loops hold right now (after <see cref="Run"/>), so a latch keeps
    /// its value when an input changes between ticks.
    /// </summary>
    public MemoryState CurrentState()
    {
        var now = new MemoryState(state);
        if (LoopsAllowed && HasLoops && !HasCycle)
            foreach (var (id, v) in memo)
                if (IsGate(byId[id])) now[id] = Pack(Join(v, Library.Chips[byId[id].Type]));
        return now;
    }

    /// <summary>Plain logic: not a terminal, the clock or a memory part.</summary>
    static bool IsGate(Node n) =>
        !n.IsIO && n.Type != "CLK" && Library.Chips.TryGetValue(n.Type, out var s) && !s.IsStateful;

    static long Pack(bool[] v)
    {
        long bits = 0;
        for (int i = 0; i < v.Length && i < 64; i++) if (v[i]) bits |= 1L << i;
        return bits;
    }

    static bool[] Unpack(long bits, int count)
    {
        var v = new bool[count];
        for (int i = 0; i < count && i < 64; i++) v[i] = ((bits >> i) & 1) == 1;
        return v;
    }

    /// <summary>Input row number <paramref name="row"/> in binary counting order (input 0 is the low bit).</summary>
    public static bool[] Row(long row, int inputCount)
    {
        var v = new bool[inputCount];
        for (int i = 0; i < inputCount; i++) v[i] = ((row >> i) & 1) == 1;
        return v;
    }

    /// <summary>
    /// Rows to show for a board without tests (sandbox, workshop): every combination while there are at most
    /// 256, otherwise 256 of them spread evenly from all zeros to all ones.
    /// </summary>
    public static bool[][] ShownRows(int inputCount)
    {
        if (inputCount <= 8) return AllRows(inputCount);
        long last = (1L << inputCount) - 1;
        return Enumerable.Range(0, 256).Select(i => Row(last * i / 255, inputCount)).ToArray();
    }

    /// <summary>Every input combination, in binary counting order.</summary>
    public static bool[][] AllRows(int inputCount) =>
        Enumerable.Range(0, 1 << inputCount).Select(r => Row(r, inputCount)).ToArray();

    /// <summary>The row number of a set of input values (the inverse of <see cref="Row"/>).</summary>
    public static long RowOf(bool[] inputs)
    {
        long row = 0;
        for (int i = 0; i < inputs.Length; i++) if (inputs[i]) row |= 1L << i;
        return row;
    }
}
