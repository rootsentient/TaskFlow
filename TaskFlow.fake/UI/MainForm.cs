using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TaskFlow.Data;
using TaskFlow.Models;
namespace TaskFlow.UI;
public sealed class MainForm : Form
{
    private readonly Repository repo;
    private readonly Account user;
    private readonly Panel body;
    private readonly Label heading, subheading;
    private readonly Dictionary<string,Button> nav=new();
    private string page="Tổng quan";
    public bool LogoutRequested {get;private set;}
    public MainForm(Repository repository,Account account)
    {
        repo=repository;user=account;Text="TaskFlow | Hệ thống quản lý công việc";StartPosition=FormStartPosition.CenterScreen;Size=new Size(1270,800);MinimumSize=new Size(980,650);Font=Theme.Font();BackColor=Theme.Background;
        var shell=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Margin=Padding.Empty};shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,244));shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));shell.RowStyles.Add(new RowStyle(SizeType.Percent,100));Controls.Add(shell);
        var sidebar=new TableLayoutPanel{Dock=DockStyle.Fill,BackColor=Theme.Navy,Margin=Padding.Empty,Padding=new Padding(15),ColumnCount=1,RowCount=3};sidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));sidebar.RowStyles.Add(new RowStyle(SizeType.AutoSize));sidebar.RowStyles.Add(new RowStyle(SizeType.Percent,100));sidebar.RowStyles.Add(new RowStyle(SizeType.AutoSize));shell.Controls.Add(sidebar,0,0);
        // Size text rows to their actual font height instead of placing labels at fixed coordinates.
        var brand=new TableLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,ColumnCount=1,RowCount=2,Margin=Padding.Empty,Padding=new Padding(5,12,0,20)};
        brand.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        brand.RowStyles.Add(new RowStyle(SizeType.AutoSize));brand.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var logo=Theme.Label("TASKFLOW",18,true,Color.White);logo.Margin=new Padding(0,0,0,5);
        var workspace=Theme.Label("WORKSPACE  /  01",9,false,Color.FromArgb(156,175,207));workspace.Margin=Padding.Empty;
        brand.Controls.Add(logo,0,0);brand.Controls.Add(workspace,0,1);sidebar.Controls.Add(brand,0,0);
        var menu=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true};sidebar.Controls.Add(menu,0,1);
        AddNav("Tổng quan");AddNav("Công việc");AddNav("Dự án");if(user.IsAdmin)AddNav("Thành viên");AddNav("Báo cáo");
        void AddNav(string text){var b=new Button{Text="   "+text,TextAlign=ContentAlignment.MiddleLeft,Width=202,Height=46,FlatStyle=FlatStyle.Flat,BackColor=Theme.Navy,ForeColor=Color.White,Font=Theme.Font(11,FontStyle.Bold),Cursor=Cursors.Hand,Margin=new Padding(0,0,0,6)};b.FlatAppearance.BorderSize=0;b.Click+=(s,e)=>Go(text);menu.Controls.Add(b);nav[text]=b;}
        var bottom=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,FlowDirection=FlowDirection.TopDown,WrapContents=false,Margin=Padding.Empty};bottom.Controls.Add(Theme.Label(user.FullName,10,true,Color.White));bottom.Controls.Add(Theme.Label(user.RoleLabel,9,false,Color.FromArgb(167,183,208)));bottom.Controls.Add(Theme.Button("Đổi mật khẩu",(s,e)=>EditorForm.Password(this,repo,user),false,202));bottom.Controls.Add(Theme.Button("Đăng xuất",(s,e)=>{LogoutRequested=true;Close();},false,202));sidebar.Controls.Add(bottom,0,2);
        var content=new TableLayoutPanel{Dock=DockStyle.Fill,Margin=Padding.Empty,Padding=new Padding(24,18,24,20),ColumnCount=1,RowCount=2};content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));content.RowStyles.Add(new RowStyle(SizeType.AutoSize));content.RowStyles.Add(new RowStyle(SizeType.Percent,100));shell.Controls.Add(content,1,0);
        var header=new TableLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,ColumnCount=1,RowCount=2,Margin=Padding.Empty,Padding=new Padding(0,0,0,17)};
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        header.RowStyles.Add(new RowStyle(SizeType.AutoSize));header.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        heading=Theme.Label("",23,true);heading.Margin=new Padding(0,0,0,5);
        subheading=Theme.Label("",10,false,Theme.Muted);subheading.Margin=new Padding(1,0,0,0);
        header.Controls.Add(heading,0,0);header.Controls.Add(subheading,0,1);content.Controls.Add(header,0,0);
        // Reflow the subtitle when the user resizes the window.
        header.SizeChanged+=(s,e)=>{int width=header.ClientSize.Width-header.Padding.Horizontal-2;if(width>=100&&subheading.MaximumSize.Width!=width)subheading.MaximumSize=new Size(width,0);};
        body=new Panel{Dock=DockStyle.Fill};content.Controls.Add(body,0,1);Go("Tổng quan");
    }
    private void Go(string name)
    {
        page=name;heading.Text=name;subheading.Text=name switch{"Tổng quan"=>"Xin chào! Theo dõi tiến độ và các công việc cần xử lý.","Công việc"=>"Lập kế hoạch, phân công và theo dõi tiến độ công việc.","Dự án"=>"Quản lý các nhóm công việc theo từng dự án.","Thành viên"=>"Quản lý tài khoản, vai trò và quyền truy cập.",_=>"Tổng hợp tiến độ công việc và xuất dữ liệu báo cáo."};
        foreach(var (key,b) in nav)b.BackColor=key==name?Theme.Blue:Theme.Navy;
        while(body.Controls.Count>0)body.Controls[0].Dispose();
        try {switch(name){case "Tổng quan":Dashboard();break;case "Công việc":TaskPage();break;case "Dự án":ProjectPage();break;case "Thành viên":AccountPage();break;default:ReportPage();break;}}catch(Exception ex){Theme.Error(this,ex);}
    }
    private void RefreshPage()=>Go(page);
    private static TableLayoutPanel Stack(params int[] rows){var t=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=rows.Length,Margin=Padding.Empty};t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));foreach(var h in rows)t.RowStyles.Add(h==-2?new RowStyle(SizeType.AutoSize):h<0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,h));return t;}
    private static FlowLayoutPanel Toolbar()=>new(){Dock=DockStyle.Fill,WrapContents=false,AutoScroll=true,FlowDirection=FlowDirection.LeftToRight,Margin=Padding.Empty,Padding=new Padding(0,3,0,0)};
    private static TableLayoutPanel Card(string name,int value,Color accent,string note)
    {
        var p=new TableLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,
            BackColor=Color.White,Margin=new Padding(0,0,10,10),Padding=new Padding(12),ColumnCount=2,RowCount=3};
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,13));
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        for(int i=0;i<3;i++)p.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var strip=new Panel{BackColor=accent,Dock=DockStyle.Fill,Margin=new Padding(0,0,8,0)};
        p.Controls.Add(strip,0,0);p.SetRowSpan(strip,3);
        var title=Theme.Label(name,10,true,Theme.Muted);title.Margin=new Padding(0,0,0,4);
        var number=Theme.Label(value.ToString(),25,true,accent);number.Margin=new Padding(0,0,0,4);
        var caption=Theme.Label(note,9,false,Theme.Muted);caption.Margin=Padding.Empty;
        p.Controls.Add(title,1,0);p.Controls.Add(number,1,1);p.Controls.Add(caption,1,2);
        p.SizeChanged+=(s,e)=>{
            int width=p.ClientSize.Width-p.Padding.Horizontal-13;
            if(width>=60&&title.MaximumSize.Width!=width){title.MaximumSize=new Size(width,0);caption.MaximumSize=new Size(width,0);}
        };
        return p;
    }
    private static TableLayoutPanel Cards(List<WorkItem> tasks)
    {
        var t=new TableLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,ColumnCount=4,RowCount=1,Margin=Padding.Empty};
        for(int i=0;i<4;i++)t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,25));
        t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        t.Controls.Add(Card("Tổng công việc",tasks.Count,Theme.Blue,"Tất cả trạng thái"),0,0);
        t.Controls.Add(Card("Đang thực hiện",tasks.Count(x=>x.Status=="Đang thực hiện"),Color.FromArgb(190,111,14),"Đang xử lý"),1,0);
        t.Controls.Add(Card("Hoàn thành",tasks.Count(x=>x.Status=="Hoàn thành"),Theme.Green,"Đã hoàn tất"),2,0);
        t.Controls.Add(Card("Quá hạn",tasks.Count(x=>x.IsOverdue),Theme.Red,"Cần xử lý"),3,0);
        return t;
    }
    private static DataGridView TaskGrid()=>Theme.Grid(("Mã",8),("Công việc",29),("Dự án",19),("Phụ trách",17),("Ưu tiên",12),("Trạng thái",16),("Hạn",13),("Tiến độ",10));
    private static void FillTasks(DataGridView g,IEnumerable<WorkItem> tasks){g.Rows.Clear();foreach(var t in tasks){int i=g.Rows.Add($"CV{t.Id:000}",t.Title,t.ProjectName,t.AssigneeName,t.Priority,t.Status,t.DueDate.ToString("dd/MM/yyyy"),t.IsOverdue?"Quá hạn":t.Status=="Hoàn thành"?"Xong":"Đúng hạn");var r=g.Rows[i];r.Tag=t;if(t.IsOverdue)r.Cells[7].Style.ForeColor=Theme.Red;if(t.Status=="Hoàn thành")r.Cells[5].Style.ForeColor=Theme.Green;if(t.Priority=="Khẩn cấp")r.Cells[4].Style.ForeColor=Theme.Red;}}
    private void Dashboard(){var tasks=repo.Tasks(user);var stack=Stack(-2,-2,-1,48);body.Controls.Add(stack);stack.Controls.Add(Cards(tasks),0,0);var section=Theme.Label("Công việc cần theo dõi",16,true);section.Margin=new Padding(0,4,0,10);stack.Controls.Add(section,0,1);var g=TaskGrid();FillTasks(g,tasks.Where(t=>t.Status!="Hoàn thành").OrderByDescending(t=>t.IsOverdue).ThenBy(t=>t.DueDate));stack.Controls.Add(g,0,2);var bar=Toolbar();bar.Controls.Add(Theme.Button("Xem công việc",(s,e)=>Go("Công việc"),true,155));stack.Controls.Add(bar,0,3);}
    private T? Selected<T>(DataGridView grid) where T:class{var v=grid.CurrentRow?.Tag as T;if(v==null)MessageBox.Show(this,"Vui lòng chọn một dòng dữ liệu.","TaskFlow");return v;}
    private void Safe(Action action){try{action();}catch(Exception ex){Theme.Error(this,ex);}}
    private bool Confirm(string message)=>MessageBox.Show(this,message,"Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes;
    private void TaskPage()
    {
        var tasks=repo.Tasks(user);var stack=Stack(46,46,-1,30);body.Controls.Add(stack);var bar=Toolbar();stack.Controls.Add(bar,0,0);var filter=Toolbar();stack.Controls.Add(filter,0,1);var g=TaskGrid();stack.Controls.Add(g,0,2);var count=Theme.Label("",10,false,Theme.Muted);stack.Controls.Add(count,0,3);
        var search=Theme.TextBox();search.Dock=DockStyle.None;search.Width=230;search.PlaceholderText="Tìm tên công việc...";search.Margin=new Padding(0,4,8,0);filter.Controls.Add(search);
        var statuses=Theme.Combo(new[]{"Mọi trạng thái"}.Concat(Options.Statuses).Cast<object>());statuses.Dock=DockStyle.None;statuses.Width=160;statuses.Margin=new Padding(0,4,8,0);filter.Controls.Add(statuses);
        var priorities=Theme.Combo(new[]{"Mọi ưu tiên"}.Concat(Options.Priorities).Cast<object>());priorities.Dock=DockStyle.None;priorities.Width=135;priorities.Margin=new Padding(0,4,8,0);filter.Controls.Add(priorities);
        var projects=Theme.Combo(new[]{"Mọi dự án"}.Concat(repo.Projects(user).Select(p=>p.Name)).Cast<object>());projects.Dock=DockStyle.None;projects.Width=160;projects.Margin=new Padding(0,4,8,0);filter.Controls.Add(projects);
        void Apply(){var q=tasks.Where(t=>t.Title.Contains(search.Text.Trim(),StringComparison.CurrentCultureIgnoreCase)&&(statuses.SelectedIndex==0||t.Status==(string?)statuses.SelectedItem)&&(priorities.SelectedIndex==0||t.Priority==(string?)priorities.SelectedItem)&&(projects.SelectedIndex==0||t.ProjectName==(string?)projects.SelectedItem)).ToList();FillTasks(g,q);count.Text=$"Hiển thị {q.Count} / {tasks.Count} công việc";}
        search.TextChanged+=(s,e)=>Apply();statuses.SelectedIndexChanged+=(s,e)=>Apply();priorities.SelectedIndexChanged+=(s,e)=>Apply();projects.SelectedIndexChanged+=(s,e)=>Apply();Apply();
        if(user.IsAdmin){bar.Controls.Add(Theme.Button("+ Thêm công việc",(s,e)=>Safe(()=>{if(EditorForm.Task(this,repo,user,null))RefreshPage();}),true,150));bar.Controls.Add(Theme.Button("Chỉnh sửa",(s,e)=>Safe(()=>{if(Selected<WorkItem>(g) is WorkItem t&&EditorForm.Task(this,repo,user,t))RefreshPage();}),false,100));bar.Controls.Add(Theme.Button("Xóa",(s,e)=>Safe(()=>{if(Selected<WorkItem>(g) is WorkItem t&&Confirm($"Xóa công việc '{t.Title}'?")){repo.DeleteTask(user,t.Id);RefreshPage();}}),false,65));}
        bar.Controls.Add(Theme.Button("Cập nhật tiến độ",(s,e)=>Safe(()=>{if(Selected<WorkItem>(g) is WorkItem t&&EditorForm.Status(this,repo,user,t))RefreshPage();}),!user.IsAdmin,150));
        void Details(){if(Selected<WorkItem>(g) is WorkItem t)MessageBox.Show(this,$"{t.Title}\n\nDự án: {t.ProjectName}\nPhụ trách: {t.AssigneeName}\nNgày bắt đầu: {t.StartDate:dd/MM/yyyy}\nHạn: {t.DueDate:dd/MM/yyyy}\nƯu tiên: {t.Priority}\nTrạng thái: {t.Status}\n\nMô tả: {t.Description}","Chi tiết công việc");}
        bar.Controls.Add(Theme.Button("Chi tiết",(s,e)=>Details(),false,90));g.CellDoubleClick+=(s,e)=>{if(e.RowIndex>=0)Details();};
    }
    private void ProjectPage()
    {
        var stack=Stack(48,-1);body.Controls.Add(stack);var bar=Toolbar();stack.Controls.Add(bar,0,0);var g=Theme.Grid(("Mã",12),("Tên dự án",28),("Mô tả",45),("Trạng thái",20),("Số việc",12));stack.Controls.Add(g,0,1);var tasks=repo.Tasks(user);foreach(var p in repo.Projects(user)){int i=g.Rows.Add($"DA{p.Id:000}",p.Name,p.Description,p.Status,tasks.Count(t=>t.ProjectId==p.Id));g.Rows[i].Tag=p;}
        if(user.IsAdmin){bar.Controls.Add(Theme.Button("+ Thêm dự án",(s,e)=>Safe(()=>{if(EditorForm.ProjectEditor(this,repo,user,null))RefreshPage();}),true,140));bar.Controls.Add(Theme.Button("Chỉnh sửa",(s,e)=>Safe(()=>{if(Selected<Project>(g) is Project p&&EditorForm.ProjectEditor(this,repo,user,p))RefreshPage();}),false));bar.Controls.Add(Theme.Button("Xóa dự án",(s,e)=>Safe(()=>{if(Selected<Project>(g) is Project p&&Confirm($"Xóa dự án '{p.Name}'?")){repo.DeleteProject(user,p.Id);RefreshPage();}}),false));}else bar.Controls.Add(Theme.Label("Các dự án có công việc được giao cho bạn.",10,false,Theme.Muted));
    }
    private void AccountPage()
    {
        var stack=Stack(48,-1);body.Controls.Add(stack);var bar=Toolbar();stack.Controls.Add(bar,0,0);var g=Theme.Grid(("Mã",10),("Họ và tên",30),("Tên đăng nhập",25),("Vai trò",20),("Trạng thái",20));stack.Controls.Add(g,0,1);foreach(var a in repo.Accounts(user)){int i=g.Rows.Add($"NV{a.Id:000}",a.FullName,a.Username,a.RoleLabel,a.Active?"Hoạt động":"Đã khóa");g.Rows[i].Tag=a;}
        bar.Controls.Add(Theme.Button("+ Thêm thành viên",(s,e)=>Safe(()=>{if(EditorForm.AccountEditor(this,repo,user,null))RefreshPage();}),true,165));bar.Controls.Add(Theme.Button("Sửa / khóa tài khoản",(s,e)=>Safe(()=>{if(Selected<Account>(g) is Account a&&EditorForm.AccountEditor(this,repo,user,a))RefreshPage();}),false,180));
    }
    private void ReportPage()
    {
        var tasks=repo.Tasks(user);var stack=Stack(-2,-2,-1,48);body.Controls.Add(stack);stack.Controls.Add(Cards(tasks),0,0);var progress=tasks.Count==0?0:(int)Math.Round(tasks.Count(t=>t.Status=="Hoàn thành")*100.0/tasks.Count);var title=Theme.Label($"Báo cáo theo dự án  |  Tỷ lệ hoàn thành: {progress}%",16,true);title.Margin=new Padding(0,4,0,10);stack.Controls.Add(title,0,1);var g=Theme.Grid(("Dự án",32),("Tổng số",15),("Chưa bắt đầu",17),("Đang làm",17),("Hoàn thành",17),("Quá hạn",15),("Tỷ lệ",15));stack.Controls.Add(g,0,2);
        foreach(var p in repo.Projects(user)){var items=tasks.Where(t=>t.ProjectId==p.Id).ToList();int done=items.Count(t=>t.Status=="Hoàn thành");g.Rows.Add(p.Name,items.Count,items.Count(t=>t.Status=="Chưa bắt đầu"),items.Count(t=>t.Status=="Đang thực hiện"),done,items.Count(t=>t.IsOverdue),items.Count==0?"0%":$"{Math.Round(done*100.0/items.Count)}%");}
        var bar=Toolbar();stack.Controls.Add(bar,0,3);bar.Controls.Add(Theme.Button("Xuất báo cáo CSV",(s,e)=>Safe(()=>Export(g)),true,175));
    }
    private void Export(DataGridView g)
    {
        using var dialog=new SaveFileDialog{Filter="Tệp CSV (*.csv)|*.csv",FileName=$"TaskFlow_BaoCao_{DateTime.Today:yyyyMMdd}.csv",DefaultExt="csv"};if(dialog.ShowDialog(this)!=DialogResult.OK)return;
        static string Csv(string s){if(s.Length>0&&"=+-@\t\r\n".Contains(s[0]))s="'"+s;return "\""+s.Replace("\"","\"\"")+"\"";}
        using var writer=new StreamWriter(dialog.FileName,false,new UTF8Encoding(true));writer.WriteLine(string.Join(",",g.Columns.Cast<DataGridViewColumn>().Select(c=>Csv(c.HeaderText))));foreach(DataGridViewRow row in g.Rows)writer.WriteLine(string.Join(",",row.Cells.Cast<DataGridViewCell>().Select(c=>Csv(c.Value?.ToString()??""))));MessageBox.Show(this,"Xuất báo cáo thành công.","TaskFlow");
    }
}
