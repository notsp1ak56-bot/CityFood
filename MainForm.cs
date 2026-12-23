using System;
using System.Linq;
using System.Windows.Forms;

namespace CityFood {
 public partial class MainForm : Form {
    private readonly Board board;
    private readonly Pulse pulse = new Pulse();
    private readonly Audio audio = new Audio();
    private bool guide;
    private Order Current { get { return lbOrders.SelectedItem as Order; } }

    public MainForm() : this(new Board()) {}
    public MainForm(Board source) {
        board=source;
        InitializeComponent();
        delivery.Start();
        Bind();
        Run(delegate {
            for(int i=0;i<3;i++) board.Add();
            RefreshQueue(board.Orders.First());
            audio.Play("welcome");
        });
    }
    private void Run(Action operation) {
        try { operation(); }
        catch(Exception ex) { Status(ex.Message); audio.Play("error"); }
    }
    private void Status(string text) { lblStatus.Text="  "+text; }
    private Order Require() {
        if(Current==null) throw new InvalidOperationException("Выберите заказ или добавьте новый по F2.");
        return Current;
    }
    private void RefreshQueue(Order selected) {
        lbOrders.Items.Clear();
        foreach(var o in board.Orders.OrderBy(o=>o.Stage<3?0:o.Stage)) lbOrders.Items.Add(o);
        lbOrders.SelectedItem=selected;
        Render();
    }
    private void Render() {
        guide=false;
        rtfDoc.Height=58; rtfDoc.ScrollBars=RichTextBoxScrollBars.None;
        var o=Current;
        lblCount.Text="Заказы   ·   "+board.Orders.Count(x=>x.Stage<4);
        lblOrder.Text=o==null?"Нет заказов":"Заказ № "+o.Id;
        lblState.Text=o==null?"":o.State;
        lbItems.Items.Clear();
        if(o!=null) foreach(var item in o.Items) lbItems.Items.Add(item);
        if(lbItems.Items.Count>0) lbItems.SelectedIndex=0;
        rtfDoc.Text=o==null?"  Добавьте заказ по F2.":"  Комментарий клиента\n  "+o.Note;
        lblTotal.Text="Итого     "+(o==null?0:o.Total)+" ₽";
        btnMeal.Enabled=btnPlus.Enabled=btnMinus.Enabled=o!=null && o.Stage<2;
        btnCancel.Visible=o!=null && o.Stage==0;
        LoadRiders(null);
        Status("F1   Справка        F2   Новый заказ        F3   Поиск        Enter   Следующий этап        Del   Отмена заказа");
    }
    void LoadRiders(Rider selected) {
        var o=Current;
        cbCourier.Items.Clear();
        foreach(var r in board.Menu.Riders)
            if(!board.Busy(r.Name) || (o!=null && o.Courier==r.Name)) cbCourier.Items.Add(r);
        cbCourier.SelectedItem=o!=null && o.Courier!=null ? board.Menu.Riders.Find(r=>r.Name==o.Courier) : selected;
        cbCourier.Enabled=o!=null && o.Stage==2 && cbCourier.Items.Count>0;
        UpdateAction();
    }
    void UpdateAction() {
        var o=Current;
        int stage=o==null?-1:o.Stage;
        lblCourier.Text=stage<2?"Курьер  ·  выбор после сборки":stage==2?
            (cbCourier.Items.Count==0?"Все заняты. Дождитесь курьера или добавьте нового.":"Выберите свободного курьера"):"Курьер";
        btnNext.Enabled=stage>=0 && (stage<2 || (stage==2 && cbCourier.SelectedItem!=null));
        btnNext.Text=stage<0?"Нет заказа":stage==0?"Начать сборку":stage==1?"Завершить сборку":
            stage==2?"Передать курьеру":stage==3?"В пути   ·   осталось "+o.Remaining(board.Now)+" с":
            "Доставлен за "+o.Duration+" с";
    }
    void TickDelivery() {
        if(!board.Orders.Any(o=>o.Stage==3)) return;
        if(board.Update(board.Now)) {
            lblCount.Text="Заказы   ·   "+board.Orders.Count(x=>x.Stage<4);
            if(Current!=null) lblState.Text=Current.State;
            LoadRiders(cbCourier.SelectedItem as Rider);
        }
        if(Current!=null && Current.Stage>=3) UpdateAction();
        lbOrders.Invalidate();
    }
    void Edit(bool rider) {
        var order=Current;
        Rider added=null;
        Item item=null;
        using(var dialog=new Entry(board.Menu,rider,(name,n)=>{
            if(rider) added=board.Menu.AddRider(name,n);
            else {
                if(order==null || order.Stage>=2 || order.Items.Count>=100)
                    throw new InvalidOperationException("Добавление позиций недоступно.");
                var match=order.Items.Find(m=>String.Equals(m.Title,name.Trim(),StringComparison.OrdinalIgnoreCase) && m.Price==(int)n);
                if(match!=null && match.Qty>=99) throw new InvalidOperationException("Максимум 99 порций.");
                item=order.Put(board.Menu.AddMeal(name,(int)n));
            }
        })) {
            if(dialog.ShowDialog(this)!=DialogResult.OK) return;
        }
        if(rider) {
            LoadRiders(cbCourier.SelectedItem as Rider);
            Status("Добавлен курьер   "+added);
        } else {
            Render();
            lbItems.SelectedItem=item;
            lbOrders.Invalidate();
        }
        lbOrders.Focus();
        try { board.Menu.Save(); }
        catch(Exception ex) { Status("Данные доступны только до закрытия. "+ex.Message); }
    }
    private void AddOrder() {
        var o=board.Add();
        RefreshQueue(o);
        pulse.Start();
        lblNotice.Text="  Новый заказ   № "+o.Id;
        tmrAnimation.Start();
        audio.Play("new");
        lbOrders.Focus();
    }
    private void CancelOrder() {
        var o=Require();
        if(o.Stage!=0) throw new InvalidOperationException("Отменить можно только новый заказ.");
        if(Confirm("Отменить заказ № "+o.Id+"?")) {
            board.Cancel(o);
            RefreshQueue(board.Orders.OrderBy(x=>x.Stage<3?0:x.Stage).FirstOrDefault());
            audio.Play("success");
        }
    }
    private bool Confirm(string question) {
        return MessageBox.Show(this,question,"Подтверждение",MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;
    }
    private void Advance() {
        var o=Require();
        var rider=cbCourier.SelectedItem as Rider;
        string courier=rider==null?null:rider.Name;
        if(o.Stage==2 && courier!=null && !Confirm("Передать заказ № "+o.Id+" курьеру "+courier+"?")) return;
        board.Advance(o,courier);
        RefreshQueue(o);
        audio.Play("success");
        lbOrders.Focus();
    }
    private void Change(int delta) {
        var o=Require();
        int i=lbItems.SelectedIndex;
        o.Change(lbItems.SelectedItem as Item,delta);
        Render();
        lbItems.SelectedIndex=Math.Min(i,o.Items.Count-1);
        lbOrders.Invalidate();
        audio.Play("success");
    }
    private void Search() {
        int id;
        if(!int.TryParse(tbCode.Text,out id)) throw new FormatException("Введите номер заказа цифрами.");
        var o=board.Orders.Find(x=>x.Id==id);
        if(o==null) throw new InvalidOperationException("Заказ не найден.");
        lbOrders.SelectedItem=o;
        Render();
        lbOrders.Focus();
    }
    private void Guide() {
        if(guide) {Render();return;}
        rtfDoc.ScrollBars=RichTextBoxScrollBars.Vertical; rtfDoc.Height=290; rtfDoc.BringToFront();
        rtfDoc.Text=Documents.Read("guide");
        guide=true;
        rtfDoc.Focus();
        Status("Инструкция открыта. Для возврата нажмите F1 или Esc.");
    }
 }
}
