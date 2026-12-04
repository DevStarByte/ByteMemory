using ByteMemory.Sim;

namespace ByteMemory.UI;

/// <summary>What the coach can see of the player's progress on the board.</summary>
public sealed record CoachState(CircuitData Circuit, string? Placing, int Toggles, bool TestsStarted, int Ticks = 0)
{
    public bool Has(string type) => Circuit.Nodes.Any(n => n.Type == type);

    public bool InputWired(Node n, int pin) => Circuit.Wires.Any(w => w.ToNode == n.Id && w.ToPin == pin);

    public bool OutWired => Circuit.Nodes.Where(n => n.Type == "OUT").All(o => InputWired(o, 0));
}

/// <summary>One instruction; it is ticked off as soon as <see cref="Done"/> sees it happen on the board.</summary>
public sealed record CoachStep(string Text, Func<CoachState, bool> Done);

/// <summary>Step-by-step guidance for the first lessons and the first contract.</summary>
public static class Coaching
{
    public static CoachStep[]? For(string levelId) => levelId switch
    {
        "not" =>
        [
            new(Loc.T("Click NAND in the parts bar above the board."), s => s.Placing == "NAND" || s.Has("NAND")),
            new(Loc.T("Click on the board to drop the NAND."), s => s.Has("NAND")),
            new(Loc.T("Drag from the pin on A to the NAND's a input. Then drag from A again to its b input."),
                s => s.Circuit.Nodes.Any(n => n.Type == "NAND" && s.InputWired(n, 0) && s.InputWired(n, 1))),
            new(Loc.T("Drag from the NAND's output pin on its right edge to OUT."), s => s.OutWired),
            new(Loc.T("Click A to flip it between 0 and 1. OUT should always show the opposite."), s => s.Toggles >= 2),
            new(Loc.T("Press Run tests in the panel on the right to check every case."), s => s.TestsStarted),
        ],
        "and" =>
        [
            new(Loc.T("New part: NOT. A NAND followed by a NOT gives you AND. Place one of each."), s => s.Has("NAND") && s.Has("NOT")),
            new(Loc.T("Wire A and B into the NAND, the NAND into the NOT, and the NOT into OUT."), s => s.OutWired),
            new(Loc.T("Run tests when you're ready."), s => s.TestsStarted),
        ],
        "l-sr" =>
        [
            new(Loc.T("Wires may loop on this board. Place two NOR gates."), s => s.Circuit.Nodes.Count(n => n.Type == "NOR") >= 2),
            new(Loc.T("Wire R into one NOR and S into the other. Then wire each NOR's output into the other NOR's free input."),
                s => s.Circuit.Nodes.Where(n => n.Type == "NOR").Count(n => s.InputWired(n, 0) && s.InputWired(n, 1)) >= 2),
            new(Loc.T("Wire the output of the NOR that R goes into to Q."), s => s.OutWired),
            new(Loc.T("Flip S on and off again: Q stays on. Then flip R."), s => s.Toggles >= 3),
            new(Loc.T("Run tests. The timing diagram on the right shows every tick."), s => s.TestsStarted),
        ],
        "parity-check" or "mem-map" or "write-protect" =>
        [
            new(Loc.T("Your first contract. The client's brief is on the right. Build what it asks for."), s => s.Circuit.Wires.Count > 0),
            new(Loc.T("An input can be wired straight to an output when the logic is that simple."), s => s.OutWired),
            new(Loc.T("Run tests to deliver. The client pays when every case passes."), s => s.TestsStarted),
        ],
        _ => null,
    };
}
