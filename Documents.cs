using System.IO;
using System.Windows.Forms;
namespace CityFood {
 public static class Documents {
    private static readonly string folder=Path.Combine(Application.StartupPath,"help");
    public static string Read(string file) {
        return File.ReadAllText(Path.Combine(folder,file+".txt"),System.Text.Encoding.UTF8);
    }
 }
}
