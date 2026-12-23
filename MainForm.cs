using System;
using System.Linq;
using System.Windows.Forms;

namespace CityFood {
 public partial class MainForm : Form {
    private readonly Board board = new Board();
    private readonly Pulse pulse = new Pulse();
    private readonly Audio audio = new Audio();
    private bool guide;
    private Order Current { get { return lbOrders.SelectedItem as Order; } }

    public MainForm() {
        InitializeComponent();
        cbCourier.Items.AddRange(new object[]{"Анна К.", "Илья М.", "Роман С."});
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
        foreach(var o in board.Orders.OrderBy(o=>o.Stage==3)) lbOrders.Items.Add(o);
        lbOrders.SelectedItem=selected;
        Render();
    }
    private void Render() {
        guide=false;
        var o=Current;
        lblCount.Text="В очереди   "+board.Orders.Count(x=>x.Stage<3);
        lblOrder.Text=o==null?"Заказ не выбран":o.ToString();
        lbItems.Items.Clear();
        if(o!=null) foreach(var item in o.Items) lbItems.Items.Add(item);
        if(lbItems.Items.Count>0) lbItems.SelectedIndex=0;
        rtfDoc.Text=o==null?"Добавьте заказ по F2.":"Комментарий клиента\n"+o.Note;
        lblTotal.Text="  Итого    "+(o==null?0:o.Total)+" ₽";
        cbCourier.SelectedIndex=-1;
        if(o!=null && o.Courier!=null) cbCourier.SelectedItem=o.Courier;
        cbCourier.Enabled=o!=null && o.Stage==2;
        btnNext.Enabled=o!=null && o.Stage<3;
        btnPlus.Enabled=btnMinus.Enabled=o!=null && o.Stage<2;
        btnNext.Text=o==null?"Нет заказа":new[]{"Начать сборку    Enter","Завершить сборку    Enter","Передать курьеру    Enter","Передан курьеру"}[o.Stage];
        Status(o!=null && o.Stage==2?"Выберите курьера и подтвердите передачу.":"F1   Инструкция        F2   Новый заказ        F3   Поиск        Esc   Закрыть справку");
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
            RefreshQueue(board.Orders.OrderBy(x=>x.Stage==3).FirstOrDefault());
            audio.Play("success");
        }
    }
    private bool Confirm(string question) {
        return MessageBox.Show(this,question,"Подтверждение",MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;
    }
    private void Advance() {
        var o=Require();
        string courier=cbCourier.SelectedItem as string;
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
        rtfDoc.Text=Documents.Read("guide");
        guide=true;
        rtfDoc.Focus();
        Status("Инструкция открыта. Для возврата нажмите F1 или Esc.");
    }
 }
}
