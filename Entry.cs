using System;
using System.Drawing;
using System.Windows.Forms;
using System.Globalization;
using static CityFood.Style;
namespace CityFood {
 class Entry : Form {
    public Entry(Catalog menu,bool rider,Action<string,decimal> submit) {
        Text=rider?"Новый курьер":"Добавить блюдо";
        ClientSize=new Size(460,322); Font=Face(16); BackColor=Color.White; ForeColor=Ink;
        FormBorderStyle=FormBorderStyle.FixedDialog; StartPosition=FormStartPosition.CenterParent;
        MaximizeBox=MinimizeBox=ShowInTaskbar=false;
        Controls.Add(new Label{Text=Text,Font=Face(24,true),Bounds=new Rectangle(22,18,415,36)});
        Controls.Add(new Label{Text=rider?"Имя и фамилия":"Выберите из списка или введите название",Bounds=new Rectangle(22,68,415,24)});
        var name=new ComboBox{Name="title",MaxLength=42,Bounds=new Rectangle(24,96,412,30)};
        var value=new TextBox{Name="value",MaxLength=10,Bounds=new Rectangle(24,168,412,30)};
        if(!rider) {
            name.MaxDropDownItems=12;
            name.IntegralHeight=true;
            foreach(var m in menu.Meals) name.Items.Add(m.Title);
            name.SelectedIndexChanged+=delegate {
                if(name.SelectedIndex>=0) value.Text=menu.Meals[name.SelectedIndex].Price.ToString();
            };
        }
        Controls.Add(name);
        Controls.Add(new Label{Text=rider?"Оценка от 1 до 5, например 4,8":"Цена за порцию, ₽ (от 1 до 100 000)",Bounds=new Rectangle(22,140,418,26)});
        Controls.Add(value);
        var error=new Label{ForeColor=Color.Firebrick,Bounds=new Rectangle(22,201,420,48),Font=Face(14)};
        Controls.Add(error);
        var cancel=new ActionButton("Отмена",Paper){Bounds=new Rectangle(24,252,128,48),DialogResult=DialogResult.Cancel};
        var ok=new ActionButton(rider?"Добавить курьера":"Добавить в заказ",Yellow){Name="ok",Bounds=new Rectangle(164,252,272,48)};
        Controls.Add(cancel); Controls.Add(ok); AcceptButton=ok; CancelButton=cancel;
        ok.Click+=delegate {
            decimal n;
            if(!decimal.TryParse(value.Text.Trim().Replace(',','.'),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out n)
                || (!rider && (n<1 || n>100000 || n!=decimal.Truncate(n)))) {
                error.Text=rider?"Введите оценку от 1 до 5.":"Введите целое число от 1 до 100 000.";
                return;
            }
            try { submit(name.Text,n); DialogResult=DialogResult.OK; }
            catch(InvalidOperationException ex) {error.Text=ex.Message;}
        };
    }
 }
}
