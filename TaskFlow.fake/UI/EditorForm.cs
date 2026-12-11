using System.Drawing;
using System.Windows.Forms;
using TaskFlow.Data;
using TaskFlow.Models;
namespace TaskFlow.UI;
internal sealed class EditorForm : Form
{
    private readonly TableLayoutPanel fields;
    private int row;
    public EditorForm(string title,int height=440)
    {
        Text=title;ClientSize=new Size(540,height);StartPosition=FormStartPosition.CenterParent;FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;BackColor=Color.White;Font=Theme.Font();
        var outer=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(22),ColumnCount=1,RowCount=2};outer.RowStyles.Add(new RowStyle(SizeType.Percent,100));outer.RowStyles.Add(new RowStyle(SizeType.Absolute,46));Controls.Add(outer);
        fields=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,AutoScroll=true};fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,145));fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));outer.Controls.Add(fields,0,0);
        Actions=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.RightToLeft,Padding=new Padding(0,5,0,0)};outer.Controls.Add(Actions,0,1);
    }
    private FlowLayoutPanel Actions {get;}
    public T Field<T>(string label,T input,int height=42) where T:Control
    {
        fields.RowCount=row+1;fields.RowStyles.Add(new RowStyle(SizeType.Absolute,height));var l=Theme.Label(label,10,true);l.Anchor=AnchorStyles.Left;fields.Controls.Add(l,0,row);input.Margin=new Padding(3,6,3,6);fields.Controls.Add(input,1,row++);return input;
    }
    public void Save(Action action)
    {
        var save=Theme.Button("Lưu",(s,e)=>{try{action();DialogResult=DialogResult.OK;Close();}catch(Exception ex){Theme.Error(this,ex);}},true,95);var cancel=Theme.Button("Hủy",(s,e)=>{DialogResult=DialogResult.Cancel;Close();},false,95);Actions.Controls.Add(save);Actions.Controls.Add(cancel);AcceptButton=save;CancelButton=cancel;
    }
    private static ComboBox OptionsBox(IEnumerable<string> values,string? current=null){var c=Theme.Combo(values.Cast<object>());if(current!=null)c.SelectedItem=current;return c;}
    private static DateTimePicker DateBox(DateTime d)=>new(){Format=DateTimePickerFormat.Custom,CustomFormat="dd/MM/yyyy",Value=d,Dock=DockStyle.Fill,Font=Theme.Font()};
    public static bool Task(IWin32Window owner,Repository repo,Account actor,WorkItem? t)
    {
        using var f=new EditorForm(t==null?"Thêm công việc":"Chỉnh sửa công việc",520);
        var title=f.Field("Tên công việc *",Theme.TextBox(t?.Title??""));var desc=f.Field("Mô tả",Theme.TextBox(t?.Description??"",true),78);
        var ps=repo.Projects(actor).Where(p=>p.Status=="Đang hoạt động"||p.Id==t?.ProjectId).ToArray();var people=repo.Accounts(actor).Where(a=>a.Active||a.Id==t?.AssigneeId).ToArray();
        var project=f.Field("Dự án *",Theme.Combo(ps.Cast<object>()));var person=f.Field("Người phụ trách *",Theme.Combo(people.Cast<object>()));
        if(t!=null){project.SelectedItem=ps.FirstOrDefault(p=>p.Id==t.ProjectId);person.SelectedItem=people.FirstOrDefault(a=>a.Id==t.AssigneeId);}
        var priority=f.Field("Độ ưu tiên",OptionsBox(Options.Priorities,t?.Priority??"Trung bình"));var status=f.Field("Trạng thái",OptionsBox(Options.Statuses,t?.Status));
        var start=f.Field("Ngày bắt đầu",DateBox(t?.StartDate??DateTime.Today));var due=f.Field("Hạn hoàn thành",DateBox(t?.DueDate??DateTime.Today.AddDays(7)));
        f.Save(()=>{if(project.SelectedItem is not Project p||person.SelectedItem is not Account a)throw new ArgumentException("Cần tạo dự án hoạt động và tài khoản trước.");repo.SaveTask(actor,t?.Id??0,title.Text,desc.Text,p.Id,a.Id,(string)priority.SelectedItem!,(string)status.SelectedItem!,start.Value,due.Value);});return f.ShowDialog(owner)==DialogResult.OK;
    }
    public static bool Status(IWin32Window owner,Repository repo,Account actor,WorkItem t)
    {
        using var f=new EditorForm("Cập nhật tiến độ",190);var title=f.Field("Công việc",new Label{Text=t.Title,AutoEllipsis=true,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft});var status=f.Field("Trạng thái",OptionsBox(Options.Statuses,t.Status));f.Save(()=>repo.UpdateStatus(actor,t.Id,(string)status.SelectedItem!));return f.ShowDialog(owner)==DialogResult.OK;
    }
    public static bool ProjectEditor(IWin32Window owner,Repository repo,Account actor,Project? p)
    {
        using var f=new EditorForm(p==null?"Thêm dự án":"Chỉnh sửa dự án",295);var name=f.Field("Tên dự án *",Theme.TextBox(p?.Name??""));var desc=f.Field("Mô tả",Theme.TextBox(p?.Description??"",true),82);var status=f.Field("Trạng thái",OptionsBox(Options.ProjectStatuses,p?.Status));f.Save(()=>repo.SaveProject(actor,p?.Id??0,name.Text,desc.Text,(string)status.SelectedItem!));return f.ShowDialog(owner)==DialogResult.OK;
    }
    public static bool AccountEditor(IWin32Window owner,Repository repo,Account actor,Account? a)
    {
        using var f=new EditorForm(a==null?"Thêm thành viên":"Chỉnh sửa thành viên",340);var username=f.Field("Tên đăng nhập *",Theme.TextBox(a?.Username??""));var name=f.Field("Họ tên *",Theme.TextBox(a?.FullName??""));var role=f.Field("Vai trò",OptionsBox(new[]{"Nhân viên","Quản lý"},a?.RoleLabel));var active=f.Field("Tài khoản",new CheckBox{Text="Đang hoạt động",Checked=a?.Active??true,Dock=DockStyle.Fill});var pass=Theme.TextBox();pass.UseSystemPasswordChar=true;pass.PlaceholderText=a==null?"Tối thiểu 8 ký tự":"Bỏ trống để giữ mật khẩu cũ";f.Field("Mật khẩu",pass);
        f.Save(()=>repo.SaveAccount(actor,a?.Id??0,username.Text,name.Text,role.SelectedIndex==1?"ADMIN":"MEMBER",active.Checked,pass.Text));return f.ShowDialog(owner)==DialogResult.OK;
    }
    public static bool Password(IWin32Window owner,Repository repo,Account actor)
    {
        using var f=new EditorForm("Đổi mật khẩu",245);TextBox PasswordBox(){var p=Theme.TextBox();p.UseSystemPasswordChar=true;return p;}
        var old=f.Field("Mật khẩu hiện tại",PasswordBox());var next=f.Field("Mật khẩu mới",PasswordBox());var confirm=f.Field("Nhập lại mật khẩu",PasswordBox());f.Save(()=>{if(next.Text!=confirm.Text)throw new ArgumentException("Mật khẩu xác nhận không khớp.");repo.ChangePassword(actor,old.Text,next.Text);});return f.ShowDialog(owner)==DialogResult.OK;
    }
}
