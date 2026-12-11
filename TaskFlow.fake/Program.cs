using System.Windows.Forms;
using TaskFlow.Data;
using TaskFlow.UI;

namespace TaskFlow;
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var repo = new Repository();
        try { repo.Initialize(); }
        catch(Exception ex) { MessageBox.Show("Không thể khởi tạo dữ liệu: " + ex.Message, "TaskFlow", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
        while (true)
        {
            using var login = new LoginForm(repo);
            if (login.ShowDialog() != DialogResult.OK || login.User == null) break;
            using var main = new MainForm(repo, login.User);
            Application.Run(main);
            if (!main.LogoutRequested) break;
        }
    }
}
