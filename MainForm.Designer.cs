using System.Drawing;
using System.Windows.Forms;
using static CityFood.Style;
namespace CityFood {
 partial class MainForm {
    ListBox lbOrders,lbItems;
    Label lblNotice,lblOrder,lblTotal,lblCount,lblStatus,lblCourier,lblState;
    RichTextBox rtfDoc;
    TextBox tbCode;
    ComboBox cbCourier;
    Button btnAdd,btnCancel,btnFind,btnPlus,btnMinus,btnNext,btnMeal,btnRider,btnHelp;
    PictureBox picHint;
    Timer tmrAnimation=new Timer{Interval=160},delivery=new Timer{Interval=200};
    const AnchorStyles Wide=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top;
    const AnchorStyles BottomLeft=AnchorStyles.Left|AnchorStyles.Bottom;
    const AnchorStyles RightTop=AnchorStyles.Right|AnchorStyles.Top;
    const AnchorStyles RightBottom=AnchorStyles.Right|AnchorStyles.Bottom;
    static T Place<T>(Control parent,T c,string key,int x,int y,int w,int h,AnchorStyles anchor=AnchorStyles.Left|AnchorStyles.Top) where T:Control {
        c.Name=key; c.SetBounds(x,y,w,h); parent.Controls.Add(c); c.Anchor=anchor; return c;
    }
    static Label Caption(string text,int size,bool bold=false) {
        return new Label{Text=text,Font=Face(size,bold),TextAlign=ContentAlignment.MiddleLeft,UseMnemonic=false,AutoEllipsis=true};
    }
    void InitializeComponent() {
        SuspendLayout();
        Font=Face(16); ForeColor=Ink; BackColor=Paper; KeyPreview=true;
        AutoScaleMode=AutoScaleMode.None;
        Text="Городская Еда   •   Дисплей сборщика";
        ClientSize=new Size(1060,670); MinimumSize=new Size(990,660);
        StartPosition=FormStartPosition.CenterScreen;
        var logo=Place(this,new PictureBox(),"logo",24,16,48,48);
        logo.Paint+=delegate(object sender,PaintEventArgs e) {
            var g=e.Graphics;
            Round(g,Yellow,0,0,48,48,15);
            using(var pen=new Pen(Ink,3)) {
                g.DrawArc(pen,18,10,12,15,180,180);
                Round(g,Ink,10,16,28,22,6);
                pen.Color=Yellow;
                g.DrawArc(pen,17,18,14,12,10,160);
            }
        };
        Place(this,Caption("Городская Еда",24,true),"brand",82,9,254,36);
        lblNotice=Place(this,Caption("Дисплей сборщика",14),"notice",84,44,250,22);
        lblNotice.ForeColor=Gray;
        picHint=Place(this,new PictureBox(),"picHint",340,8,160,60);
        btnHelp=Place(this,new ActionButton("Справка   F1",Color.White),"btnHelp",532,18,130,44,RightTop);
        btnRider=Place(this,new ActionButton("+ Курьер",Color.White),"btnRider",674,18,130,44,RightTop);
        btnAdd=Place(this,new ActionButton("+ Новый заказ   F2",Yellow),"btnAdd",816,18,220,44,RightTop);
        var q=Place(this,new Card(),"queue",24,82,316,546,BottomLeft|AnchorStyles.Top);
        lblCount=Place(q,Caption("",21,true),"count",18,16,286,34);
        tbCode=Place(q,new TextBox{MaxLength=9,Font=Face(18)},"tbCode",20,65,164,30);
        tbCode.AccessibleName="Номер заказа";
        btnFind=Place(q,new ActionButton("Найти   F3",Paper),"btnFind",194,59,103,38);
        lbOrders=Place(q,new ListBox{BorderStyle=BorderStyle.None,IntegralHeight=false,DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=82},"lbOrders",12,112,292,416,BottomLeft|AnchorStyles.Top);
        lbOrders.DrawItem+=DrawOrder;
        var d=Place(this,new Card(),"details",356,82,680,546,Wide|AnchorStyles.Bottom);
        lblOrder=Place(d,Caption("",25,true),"order",22,14,208,42);
        lblState=Place(d,Caption("",16,true),"state",235,20,170,32,Wide);
        btnCancel=Place(d,new ActionButton("Отменить",Paper),"btnCancel",530,16,126,37,RightTop);
        btnCancel.ForeColor=Color.Firebrick;
        rtfDoc=Place(d,new RichTextBox{ReadOnly=true,BorderStyle=BorderStyle.None,BackColor=Cream,ForeColor=Ink,Font=Face(15),ScrollBars=RichTextBoxScrollBars.None,DetectUrls=false},"rtfDoc",24,68,632,58,Wide);
        Place(d,Caption("Состав заказа",18,true),"title",22,137,190,40);
        btnMeal=Place(d,new ActionButton("+ Блюдо",Paper),"btnMeal",400,138,130,38,RightTop);
        btnMinus=Place(d,new ActionButton("−",Paper),"btnMinus",540,138,54,38,RightTop);
        btnPlus=Place(d,new ActionButton("+",Paper),"btnPlus",602,138,54,38,RightTop);
        lbItems=Place(d,new ListBox{BorderStyle=BorderStyle.None,IntegralHeight=false,DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=44},"lbItems",24,186,632,134,Wide|AnchorStyles.Bottom);
        lbItems.DrawItem+=DrawMeal;
        lblTotal=Place(d,Caption("",21,true),"total",22,326,500,40,BottomLeft);
        lblCourier=Place(d,Caption("",15,true),"courier",22,370,632,26,BottomLeft|AnchorStyles.Right);
        cbCourier=Place(d,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Font=Face(18)},"cbCourier",24,402,632,34,BottomLeft|AnchorStyles.Right);
        btnNext=Place(d,new ActionButton("",Yellow),"btnNext",24,465,632,56,BottomLeft|AnchorStyles.Right);
        lblStatus=Place(this,Caption("",14),"status",24,630,1012,38,BottomLeft|AnchorStyles.Right);
        lblStatus.ForeColor=Gray;
        ResumeLayout(false);
    }
    void DrawOrder(object sender,DrawItemEventArgs e) {
        if(e.Index<0 || e.Index>=lbOrders.Items.Count) return;
        var o=(Order)lbOrders.Items[e.Index]; var g=e.Graphics;
        int y=e.Bounds.Y,w=e.Bounds.Width;
        bool selected=(e.State&DrawItemState.Selected)!=0;
        g.FillRectangle(Brushes.White,e.Bounds);
        Round(g,selected?Cream:Paper,0,y,w,74,14);
        if(selected) Round(g,Yellow,0,y+14,5,46,2);
        Style.Text(g,"№ "+o.Id,12,y+6,w-119,32,19,Ink,true);
        Style.Text(g,o.Total+" ₽",w-124,y+6,111,32,16,Ink,true,TextFormatFlags.Right);
        var color=new[]{Color.DarkOrange,Color.RoyalBlue,Color.SeaGreen,Color.DarkSlateBlue,Gray}[o.Stage];
        using(var brush=new SolidBrush(color)) g.FillEllipse(brush,16,y+50,9,9);
        Style.Text(g,o.State+(o.Stage==3?"   ·   "+o.Remaining(board.Now)+" с":""),30,y+39,w-36,28,15,Ink);
    }
    void DrawMeal(object sender,DrawItemEventArgs e) {
        if(e.Index<0 || e.Index>=lbItems.Items.Count) return;
        var m=(Item)lbItems.Items[e.Index]; int w=e.Bounds.Width,y=e.Bounds.Y;
        var g=e.Graphics; g.FillRectangle(Brushes.White,e.Bounds);
        if((e.State&DrawItemState.Selected)!=0) Round(g,Paper,0,y,w,42,10);
        Style.Text(g,m.Title,9,y,w-274,42,16,Ink,true);
        Style.Text(g,m.Qty+" × "+m.Price+" ₽",w-265,y,135,42,15,Gray,false,TextFormatFlags.Right);
        Style.Text(g,(m.Qty*m.Price)+" ₽",w-128,y,116,42,16,Ink,true,TextFormatFlags.Right);
    }
 }
}
