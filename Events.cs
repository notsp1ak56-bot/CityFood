using System;
using System.Windows.Forms;
namespace CityFood {
 partial class MainForm {
    private void Bind() {
        KeyDown += Shortcut;
        btnMeal.Click += delegate { Run(()=>Edit(false)); };
        btnRider.Click += delegate { Run(()=>Edit(true)); };
        cbCourier.SelectedIndexChanged += delegate { UpdateAction(); };
        delivery.Tick += delegate { TickDelivery(); };
        tbCode.KeyPress += CodePress;
        lbOrders.SelectedIndexChanged += delegate { Render(); };
        btnFind.Click += delegate { Run(Search); };
        btnAdd.Click += delegate { Run(AddOrder); };
        btnCancel.Click += delegate { Run(CancelOrder); };
        btnNext.Click += delegate { Run(Advance); };
        btnPlus.Click += delegate { Run(()=>Change(1)); };
        btnMinus.Click += delegate { Run(()=>Change(-1)); };
        btnHelp.Click += delegate { Run(Guide); };
        tmrAnimation.Tick += Animate;
        FormClosed += delegate { delivery.Dispose(); tmrAnimation.Dispose(); audio.Dispose(); if(picHint.Image!=null) picHint.Image.Dispose(); };
    }
    private void Animate(object sender, EventArgs e) {
        if(!pulse.Tick(picHint,lblNotice)) tmrAnimation.Stop();
    }
 }
}
