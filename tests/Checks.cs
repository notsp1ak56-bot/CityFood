using System;
using System.Windows.Forms;
using CityFood;
class Checks {
    static void Check(bool ok) { if(!ok) throw new Exception("Test failed"); }
    static void Reject(Action action) {
        try { action(); } catch(InvalidOperationException) { return; }
        throw new Exception("Expected rejection");
    }
    static void Fill(Form form,string button,string name,string value) {
        using(var timer=new Timer{Interval=150}) {
            timer.Tick+=delegate {
                timer.Stop();
                var dialog=Application.OpenForms[Application.OpenForms.Count-1];
                if(value==null) {
                    var choices=(ComboBox)dialog.Controls["title"];
                    choices.SelectedItem=name;
                    Check(dialog.Controls["value"].Text=="149");
                } else {
                    dialog.Controls["title"].Text=name;
                    dialog.Controls["value"].Text=value;
                }
                ((Button)dialog.Controls["ok"]).PerformClick();
                if(dialog.Visible) dialog.Close();
            };
            timer.Start();
            ((Button)form.Controls.Find(button,true)[0]).PerformClick();
        }
    }
    [STAThread] static void Main() {
        var b=new Board();
        var o=b.Add();
        Check(o.Id==101 && o.Total==900);
        o.Change(o.Items[0],1);
        Check(o.Total==1290);
        o.Change(o.Items[1],-1);
        Check(o.Items.Count==2 && o.Total==1080);
        b.Cancel(b.Add());
        Check(b.Orders.Count==1);
        b.Advance(o,null);
        Reject(()=>b.Cancel(o));
        b.Advance(o,null);
        Reject(()=>o.Change(o.Items[0],1));
        Reject(()=>b.Advance(o,null));
        Check(o.Stage==2);
        b.Advance(o,"Илья М.");
        Check(o.Stage==3 && o.Courier=="Илья М.");
        Reject(()=>b.Advance(o,"Анна К."));
        Check(o.Duration>=3 && o.Duration<=20);
        var other=b.Add();
        b.Advance(other,null); b.Advance(other,null);
        Reject(()=>b.Advance(other,"Илья М."));
        Reject(()=>b.Advance(other,"Неизвестный"));
        b.Advance(other,"Анна К.");
        Check(o.Duration!=other.Duration);
        b.Update(o.Due-1); Check(o.Stage==3);
        b.Update(o.Due); Check(o.Stage==4 && !b.Busy("Илья М."));
        b.Update(Math.Max(o.Due,other.Due)); Check(other.Stage==4);
        var path=System.IO.Path.GetTempFileName();
        var menu=new Catalog(path);
        Check(menu.Meals.Count==12);
        menu.AddMeal("Хлеб",55);
        Reject(()=>menu.AddRider(" ",3));
        Reject(()=>menu.AddRider("Тест",5.5m));
        Reject(()=>menu.AddMeal("Тест",-1));
        menu.AddRider("Курьер",4.7m); menu.Save();
        var m=menu.AddMeal("Блюдо",123); menu.Save();
        var sample=b.Add(); var total=sample.Total;
        sample.Put(m); sample.Put(m); Check(sample.Total==total+246);
        menu.AddMeal("Блюдо",555); Check(sample.Total==total+246);
        menu=new Catalog(path);
        Check(menu.Riders[3].Rating==4.7m && menu.Meals.Count==13 && menu.Meals[0].Price==55 && menu.Meals[12].Price==123);
        System.IO.File.Delete(path);
        Application.EnableVisualStyles();
        var live=new Board(new Catalog(path));
        using(var form=new MainForm(live)) {
            form.Show();
            Application.DoEvents();
            using(var bmp=new System.Drawing.Bitmap(form.Width,form.Height)){
                using(var g=System.Drawing.Graphics.FromImage(bmp)) g.CopyFromScreen(form.Location,System.Drawing.Point.Empty,bmp.Size);
                bmp.Save("docs/Screen.png");
            }
            var doc=(RichTextBox)form.Controls.Find("rtfDoc",true)[0];
            var original=doc.Text;
            ((Button)form.Controls["btnHelp"]).PerformClick();
            Check(doc.Text.Contains("F2"));
            ((Button)form.Controls["btnHelp"]).PerformClick();
            Check(doc.Text==original);
            ((Button)form.Controls["btnAdd"]).PerformClick();
            Check(((ListBox)form.Controls.Find("lbOrders",true)[0]).Items.Count==4);
            var timer=(Timer)typeof(MainForm).GetField("tmrAnimation",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(form);
            Check(timer.Enabled);
            var start=DateTime.Now;
            while(timer.Enabled && (DateTime.Now-start).TotalSeconds<6) {
                Application.DoEvents();
                System.Threading.Thread.Sleep(10);
            }
            Check(!timer.Enabled && ((PictureBox)form.Controls["picHint"]).Image==null);
            var next=(Button)form.Controls.Find("btnNext",true)[0];
            var cb=(ComboBox)form.Controls.Find("cbCourier",true)[0];
            Fill(form,"btnMeal","Ролл","375");
            Check(live.Orders[3].Total==1275);
            Fill(form,"btnMeal","Сырники",null);
            Check(live.Orders[3].Total==1424);
            Fill(form,"btnRider","Кирилл","4,6");
            Check(new Catalog(path).Riders[3].Rating==4.6m);
            System.IO.File.Delete(path);
            next.PerformClick(); next.PerformClick();
            Check(!next.Enabled && cb.Enabled && cb.SelectedIndex==-1);
            cb.SelectedIndex=0;
            Check(next.Enabled);
            live.Advance(live.Orders[3],"Кирилл");
            var list=(ListBox)form.Controls.Find("lbOrders",true)[0];
            list.SelectedIndex=0;
            Check(!cb.Items.Contains(live.Menu.Riders[3]));
            start=DateTime.Now;
            while(live.Orders[3].Stage==3 && (DateTime.Now-start).TotalSeconds<22) {
                Application.DoEvents();
                System.Threading.Thread.Sleep(10);
            }
            Check(live.Orders[3].Stage==4 && list.SelectedIndex==0 && cb.Items.Contains(live.Menu.Riders[3]));
            form.Close();
        }
        Console.WriteLine("PASS");
    }
}
