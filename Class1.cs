using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using System.IO;
using System;

public class RoundedPanel : Panel
{
    public int Radius = 20;
    protected override void OnPaint(PaintEventArgs e)

    {
        base.OnPaint(e);
        GraphicsPath path = new GraphicsPath();

        int d = Radius * 2;



        path.AddArc(0, 0, d, d, 180, 90);
        path.AddArc(Width - d, 0, d, d, 270, 90);
        path.AddArc(Width - d, Height - d, d, d, 0, 90);
        path.AddArc(d, Height - d, d, d, 90, 90);

        path.CloseFigure();

        this.Region = new Region(path);
        e.Graphics.DrawPath(
                new Pen(Color.MidnightBlue, 2), path);
    }
}










