using System;
using System.IO;
using System.Media;
using System.Windows.Forms;
namespace CityFood {
 public class Audio : IDisposable {
    private SoundPlayer player;
    public void Play(string name) {
        try {
            Dispose();
            player=new SoundPlayer(Path.Combine(Application.StartupPath,"media",name+".wav"));
            player.Load();
            player.Play();
        } catch { SystemSounds.Beep.Play(); }
    }
    public void Dispose() { if(player!=null) player.Dispose(); player=null; }
 }
}
