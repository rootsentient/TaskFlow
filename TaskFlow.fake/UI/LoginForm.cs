using System.Drawing;
using System.Windows.Forms;
using TaskFlow.Data;
using TaskFlow.Models;
namespace TaskFlow.UI;
public sealed class LoginForm : Form
{
    public Account? User {get;private set;}
    public LoginForm(Repository repo)
    {
        Text="TaskFlow | Đăng nhập";StartPosition=FormStartPosition.CenterScreen;ClientSize=new Size(880,520);FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;BackColor=Color.White;Font=Theme.Font();
        var layout=new TableLayoutPanel {Dock=DockStyle.Fill,ColumnCount=2,RowCount=1};layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,43));layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,57));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));Controls.Add(layout);
        var brand=new Panel {Dock=DockStyle.Fill,BackColor=Theme.Navy,Margin=Padding.Empty,Padding=new Padding(32)};layout.Controls.Add(brand,0,0);
        var logo=Theme.Label("TASKFLOW",27,true,Color.White);logo.Location=new Point(32,72);brand.Controls.Add(logo);
        var desc=new Label {Text="Quản lý công việc.\nKết nối đội nhóm.\nTheo dõi tiến độ.",Location=new Point(32,145),Size=new Size(285,135),Font=Theme.Font(20,FontStyle.Bold),ForeColor=Color.White};brand.Controls.Add(desc);
        var foot=Theme.Label("NỀN TẢNG QUẢN LÝ CÔNG VIỆC",9,false,Color.FromArgb(162,180,211));foot.Location=new Point(32,449);brand.Controls.Add(foot);
        var right=new Panel {Dock=DockStyle.Fill,Padding=new Padding(38,38,38,28),Margin=Padding.Empty};layout.Controls.Add(right,1,0);
        // Let labels use their actual preferred height (including Vietnamese accents and DPI scaling).
        var fields=new TableLayoutPanel {Dock=DockStyle.Fill,ColumnCount=1,RowCount=11,Margin=Padding.Empty};
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        foreach(int h in new[]{0,0,0,42,0,42,0,48,0,0,-1})
            fields.RowStyles.Add(h==0?new RowStyle(SizeType.AutoSize):h<0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,h));
        right.Controls.Add(fields);
        var heading=Theme.Label("Đăng nhập",26,true);heading.Margin=new Padding(0,0,0,8);fields.Controls.Add(heading,0,0);
        var subtitle=Theme.Label("Chào mừng bạn trở lại với TaskFlow.",11,false,Theme.Muted);subtitle.Margin=new Padding(0,0,0,20);fields.Controls.Add(subtitle,0,1);
        fields.Controls.Add(Theme.Label("Tên đăng nhập",10,true),0,2);var username=Theme.TextBox();username.PlaceholderText="Nhập tên đăng nhập";fields.Controls.Add(username,0,3);
        fields.Controls.Add(Theme.Label("Mật khẩu",10,true),0,4);var password=Theme.TextBox();password.UseSystemPasswordChar=true;password.PlaceholderText="Nhập mật khẩu";fields.Controls.Add(password,0,5);
        var show=new CheckBox {Text="Hiện mật khẩu",AutoSize=true,ForeColor=Theme.Muted};show.Margin=new Padding(0,4,0,12);show.CheckedChanged+=(s,e)=>password.UseSystemPasswordChar=!show.Checked;fields.Controls.Add(show,0,6);
        var login=Theme.Button("ĐĂNG NHẬP",(s,e)=> { try { User=repo.Login(username.Text,password.Text);if(User==null){MessageBox.Show(this,"Tên đăng nhập hoặc mật khẩu không đúng, hoặc tài khoản đã bị khóa.","TaskFlow");return;}DialogResult=DialogResult.OK;Close(); }catch(Exception ex){Theme.Error(this,ex);} });login.Dock=DockStyle.Fill;login.Margin=new Padding(0,0,0,8);fields.Controls.Add(login,0,7);AcceptButton=login;
        fields.Controls.Add(Theme.Label("Tài khoản trải nghiệm",10,true,Theme.Muted),0,8);fields.Controls.Add(Theme.Label("admin / Admin123!\nnhanvien / Member123!",10,false,Theme.Muted),0,9);
        Shown+=(s,e)=>username.Focus();
    }
}
