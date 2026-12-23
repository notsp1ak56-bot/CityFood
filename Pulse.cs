using System.Drawing;
using System.Windows.Forms;
namespace CityFood {
 public class Pulse {
    private int frame;
    public void Start() { frame=0; }
    public bool Tick(PictureBox box, Label label) {
        var old=box.Image;
        if(++frame>=16) {
            box.Image=null;
            label.Text="Дисплей сборщика";
            label.BackColor=box.BackColor;
        } else {
            label.BackColor=frame%4<2 ? Style.Yellow : box.BackColor;
            var bmp=new Bitmap(182,60);
            using(var g=Graphics.FromImage(bmp)) {
                g.Clear(box.BackColor);
                g.DrawLine(Pens.LightSeaGreen,8,47,174,47);
                int x=frame*9;
                g.FillRectangle(Brushes.Orange,x,19,30,26);
                g.DrawRectangle(Pens.White,x+9,12,12,10);
                g.FillRectangle(Brushes.White,x+13,25,4,14);
                g.FillRectangle(Brushes.White,x+8,30,14,4);
            }
            box.Image=bmp;
        }
        if(old!=null) old.Dispose();
        return frame<16;
    }
 }
}
