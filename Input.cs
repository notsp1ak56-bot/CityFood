using System.Windows.Forms;
namespace CityFood {
 partial class MainForm {
    private void CodePress(object sender, KeyPressEventArgs e) {
        e.Handled=!char.IsControl(e.KeyChar) && (e.KeyChar<'0'||e.KeyChar>'9');
    }
    private void Shortcut(object sender, KeyEventArgs e) {
        if(cbCourier.DroppedDown) return;
        switch(e.KeyCode) {
            case Keys.F1: Run(Guide); break;
            case Keys.F2: Run(AddOrder); break;
            case Keys.F3: tbCode.Focus(); tbCode.SelectAll(); break;
            case Keys.Escape: tbCode.Clear(); Render(); lbOrders.Focus(); break;
            case Keys.Delete: if(tbCode.Focused || guide) return; Run(CancelOrder); break;
            case Keys.Enter:
                if(tbCode.Focused) Run(Search);
                else if(!guide && (ActiveControl==btnMeal || ActiveControl==btnRider)) ((Button)ActiveControl).PerformClick();
                else if(!guide) Run(Advance);
                break;
            default: return;
        }
        e.SuppressKeyPress=true;
    }
 }
}
