using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ByteMemory.UI;

/// <summary>
/// ByteMemory mark: the chamfered die with pin rows on all four sides shared by ByteGPU and ByteCPU,
/// with a 3×3 array of memory cells in its core, some of them holding a 1. Drawn on a 32x32 grid.
/// </summary>
public sealed class LogoMark : Control
{
    public LogoMark()
    {
        Width = 28;
        Height = 28;
    }

    public override void Render(DrawingContext ctx)
    {
        double s = Math.Min(Bounds.Width, Bounds.Height) / 32;
        using var _ = ctx.PushTransform(Matrix.CreateScale(s, s));

        ctx.DrawGeometry(null, new Pen(Tokens.Accent, 1.8, lineJoin: PenLineJoin.Miter), Tokens.Chamfer(new Rect(7, 7, 18, 18), 5));

        var pins = new Pen(Tokens.AccentBlue, 1.4);
        foreach (var t in new[] { 12.0, 16, 20 })
        {
            ctx.DrawLine(pins, new Point(t, 1.5), new Point(t, 5.5));
            ctx.DrawLine(pins, new Point(t, 26.5), new Point(t, 30.5));
            ctx.DrawLine(pins, new Point(1.5, t), new Point(5.5, t));
            ctx.DrawLine(pins, new Point(26.5, t), new Point(30.5, t));
        }

        // The cells, row by row: lit ones hold a 1.
        const string bits = "101011110";
        var cellPen = new Pen(Tokens.Accent, 0.7);
        for (int k = 0; k < 9; k++)
        {
            var cell = new Rect(10.6 + (k % 3) * 4, 10.6 + (k / 3) * 4, 2.8, 2.8);
            if (bits[k] == '1') ctx.FillRectangle(Tokens.Accent, cell);
            else ctx.DrawRectangle(null, cellPen, cell.Deflate(0.35));
        }
    }
}
