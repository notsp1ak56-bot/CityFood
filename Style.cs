using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace CityFood {
 static class Style {
    public static Color Ink=Color.FromArgb(29,30,33), Gray=Color.FromArgb(99,101,108),
        Yellow=Color.FromArgb(255,215,36), Paper=Color.FromArgb(244,244,246), Cream=Color.FromArgb(255,247,205);
    public static Font Face(float size,bool bold=false) {
        return new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
    }
    public static void Round(Graphics g,Color color,int x,int y,int w,int h,int r) {
        using(var path=new GraphicsPath())
        using(var brush=new SolidBrush(color)) {
            int d=r*2;
            path.AddArc(x,y,d,d,180,90);
            path.AddArc(x+w-d,y,d,d,270,90);
            path.AddArc(x+w-d,y+h-d,d,d,0,90);
            path.AddArc(x,y+h-d,d,d,90,90);
            path.CloseFigure();
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.FillPath(brush,path);
        }
    }
    public static void Text(Graphics g,string text,int x,int y,int w,int h,int size,Color color,bool bold=false,TextFormatFlags align=TextFormatFlags.Left) {
        using(var f=Face(size,bold)) TextRenderer.DrawText(g,text,f,new Rectangle(x,y,w,h),color,
            align|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
    }
 }
 class ActionButton : Button {
    public Color Fill;
    public ActionButton(string caption,Color fill) {
        Text=caption; Fill=fill; FlatStyle=FlatStyle.Flat; FlatAppearance.BorderSize=0;
        Cursor=Cursors.Hand; Font=Style.Face(15,true); ForeColor=Style.Ink;
        DoubleBuffered=true;
    }
    protected override void OnPaint(PaintEventArgs e) {
        var g=e.Graphics;
        g.Clear(Parent.BackColor);
        var c=Enabled?Fill:Color.FromArgb(235,235,237);
        if(Enabled && ClientRectangle.Contains(PointToClient(Cursor.Position))) c=ControlPaint.Dark(c,0.06f);
        Style.Round(g,c,0,0,Width,Height,12);
        Style.Text(g,Text,0,0,Width,Height,15,Enabled?ForeColor:Style.Gray,true,TextFormatFlags.HorizontalCenter);
        if(Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g,new Rectangle(5,5,Width-10,Height-10));
    }
 }
 class Card : Panel {
    public Card() { DoubleBuffered=true; BackColor=Color.White; }
    protected override void OnPaint(PaintEventArgs e) {
        e.Graphics.Clear(Style.Paper);
        Style.Round(e.Graphics,BackColor,0,0,Width,Height,20);
    }
 }
}
