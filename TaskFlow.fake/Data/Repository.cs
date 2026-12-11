using Microsoft.Data.Sqlite;
using System.Globalization;
using System.Security.Cryptography;
using TaskFlow.Models;

namespace TaskFlow.Data;

public sealed class Repository
{
    public string DbPath { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TaskFlow", "taskflow_v2.db");
    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = DbPath, ForeignKeys = true }.ToString());
        connection.Open();
        return connection;
    }
    private static SqliteCommand Command(SqliteConnection connection, string sql, params (string, object)[] args)
    {
        var cmd = connection.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (name, value) in args)
            if (sql.Contains(name, StringComparison.Ordinal)) cmd.Parameters.AddWithValue(name, value);
        return cmd;
    }
    private int Execute(string sql, params (string, object)[] args)
    {
        using var conn = Open();
        using var cmd = Command(conn, sql, args);
        return cmd.ExecuteNonQuery();
    }
    private long Count(string sql, params (string, object)[] args)
    {
        using var conn = Open(); using var cmd = Command(conn, sql, args);
        return Convert.ToInt64(cmd.ExecuteScalar());
    }
    private static string Date(DateTime d) => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    private static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 120000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
    }
    private static bool Verify(string password, string stored)
    {
        try {
            var parts = stored.Split(':');
            var salt = Convert.FromBase64String(parts[0]);
            var expected = Convert.FromBase64String(parts[1]);
            return CryptographicOperations.FixedTimeEquals(expected,
                Rfc2898DeriveBytes.Pbkdf2(password, salt, 120000, HashAlgorithmName.SHA256, 32));
        } catch (Exception) { return false; }
    }
    public void Initialize()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(DbPath)!);
        using var conn = Open();
        using (var cmd = Command(conn, File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "schema.sql")))) cmd.ExecuteNonQuery();
        using var check = Command(conn, "SELECT COUNT(*) FROM accounts");
        if (Convert.ToInt64(check.ExecuteScalar()) != 0) return;
        using var tx = conn.BeginTransaction();
        void Seed(string sql, params (string, object)[] args) { using var cmd = Command(conn, sql, args); cmd.Transaction = tx; cmd.ExecuteNonQuery(); }
        foreach (var a in new[] { ("admin", "Quản lý TaskFlow", "Admin123!", "ADMIN"), ("nhanvien", "Nguyễn Minh Anh", "Member123!", "MEMBER"), ("minh", "Trần Quốc Minh", "Member123!", "MEMBER") })
            Seed("INSERT INTO accounts(username,full_name,password_hash,role) VALUES($u,$n,$p,$r)", ("$u",a.Item1),("$n",a.Item2),("$p",Hash(a.Item3)),("$r",a.Item4));
        foreach (var p in new[] { ("Website bán hàng", "Thiết kế và phát triển website thương mại điện tử."), ("Ứng dụng TaskFlow", "Xây dựng phần mềm quản lý công việc."), ("Báo cáo đồ án", "Chuẩn bị tài liệu và thuyết trình.") })
            Seed("INSERT INTO projects(name,description,status) VALUES($n,$d,'Đang hoạt động')",("$n",p.Item1),("$d",p.Item2));
        var tasks = new[] {
            ("Thiết kế giao diện đăng nhập",2,2,"Cao","Đang thực hiện",-2,3),
            ("Xây dựng cơ sở dữ liệu",2,3,"Cao","Hoàn thành",-6,-1),
            ("Phân tích yêu cầu hệ thống",2,2,"Trung bình","Hoàn thành",-8,-4),
            ("Thiết kế trang sản phẩm",1,3,"Trung bình","Chưa bắt đầu",0,7),
            ("Kiểm thử chức năng",1,2,"Khẩn cấp","Đang thực hiện",-5,-1),
            ("Viết chương 2 báo cáo",3,3,"Cao","Đang thực hiện",-1,4),
            ("Chuẩn bị slide thuyết trình",3,2,"Thấp","Chưa bắt đầu",1,9)
        };
        foreach (var t in tasks)
            Seed("INSERT INTO tasks(title,description,project_id,assignee_id,priority,status,start_date,due_date) VALUES($t,'',$p,$a,$r,$s,$b,$e)",
            ("$t",t.Item1),("$p",t.Item2),("$a",t.Item3),("$r",t.Item4),("$s",t.Item5),("$b",Date(DateTime.Today.AddDays(t.Item6))),("$e",Date(DateTime.Today.AddDays(t.Item7))));
        tx.Commit();
    }
    public Account? Login(string username, string password)
    {
        using var conn = Open(); using var cmd = Command(conn,"SELECT id,username,full_name,role,active,password_hash FROM accounts WHERE username=$u AND active=1",("$u",username.Trim()));
        using var r = cmd.ExecuteReader();
        return r.Read() && Verify(password,r.GetString(5)) ? ReadAccount(r) : null;
    }
    private static Account ReadAccount(SqliteDataReader r) => new(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetString(3),r.GetInt32(4)==1);
    private Account Current(Account actor)
    {
        using var conn = Open(); using var cmd = Command(conn,"SELECT id,username,full_name,role,active FROM accounts WHERE id=$i AND active=1",("$i",actor.Id));
        using var r = cmd.ExecuteReader();
        if (!r.Read()) throw new InvalidOperationException("Tài khoản không còn hoạt động. Vui lòng đăng nhập lại.");
        return ReadAccount(r);
    }
    private void RequireAdmin(Account actor) { if (!Current(actor).IsAdmin) throw new InvalidOperationException("Chỉ quản lý được thực hiện chức năng này."); }
    public List<Account> Accounts(Account actor)
    {
        RequireAdmin(actor);
        using var conn = Open(); using var cmd = Command(conn,"SELECT id,username,full_name,role,active FROM accounts ORDER BY full_name"); using var r=cmd.ExecuteReader();
        var result = new List<Account>(); while(r.Read()) result.Add(ReadAccount(r)); return result;
    }
    public List<Project> Projects(Account actor)
    {
        var user = Current(actor);
        using var conn = Open(); using var cmd = Command(conn,"SELECT id,name,description,status FROM projects WHERE $admin=1 OR id IN (SELECT project_id FROM tasks WHERE assignee_id=$u) ORDER BY name",("$admin",user.IsAdmin?1:0),("$u",user.Id)); using var r=cmd.ExecuteReader();
        var result = new List<Project>(); while(r.Read()) result.Add(new(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetString(3))); return result;
    }
    public List<WorkItem> Tasks(Account actor)
    {
        var user = Current(actor);
        using var conn = Open(); using var cmd = Command(conn,@"SELECT t.id,t.title,t.description,t.project_id,p.name,t.assignee_id,a.full_name,t.priority,t.status,t.start_date,t.due_date
        FROM tasks t JOIN projects p ON t.project_id=p.id JOIN accounts a ON t.assignee_id=a.id WHERE $admin=1 OR t.assignee_id=$u ORDER BY t.due_date,t.id",("$admin",user.IsAdmin?1:0),("$u",user.Id)); using var r=cmd.ExecuteReader();
        var result = new List<WorkItem>(); while(r.Read()) result.Add(new(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetInt32(3),r.GetString(4),r.GetInt32(5),r.GetString(6),r.GetString(7),r.GetString(8),DateTime.ParseExact(r.GetString(9),"yyyy-MM-dd",CultureInfo.InvariantCulture),DateTime.ParseExact(r.GetString(10),"yyyy-MM-dd",CultureInfo.InvariantCulture))); return result;
    }
    public void SaveProject(Account actor, int id, string name, string description, string status)
    {
        RequireAdmin(actor); name=name.Trim();
        if (name.Length==0 || !Options.ProjectStatuses.Contains(status)) throw new ArgumentException("Tên và trạng thái dự án không hợp lệ.");
        if (Count("SELECT COUNT(*) FROM projects WHERE name=$n AND id<>$i",("$n",name),("$i",id))>0) throw new ArgumentException("Tên dự án đã tồn tại.");
        Execute(id==0?"INSERT INTO projects(name,description,status) VALUES($n,$d,$s)":"UPDATE projects SET name=$n,description=$d,status=$s WHERE id=$i",("$n",name),("$d",description.Trim()),("$s",status),("$i",id));
    }
    public void DeleteProject(Account actor,int id)
    {
        RequireAdmin(actor);
        if(Count("SELECT COUNT(*) FROM tasks WHERE project_id=$i",("$i",id))>0) throw new InvalidOperationException("Không thể xóa dự án đang chứa công việc.");
        Execute("DELETE FROM projects WHERE id=$i",("$i",id));
    }
    public void SaveTask(Account actor,int id,string title,string description,int projectId,int assigneeId,string priority,string status,DateTime start,DateTime due)
    {
        RequireAdmin(actor); title=title.Trim();
        if(title.Length==0) throw new ArgumentException("Vui lòng nhập tên công việc.");
        if(due.Date<start.Date) throw new ArgumentException("Hạn hoàn thành không được trước ngày bắt đầu.");
        if(!Options.Priorities.Contains(priority)||!Options.Statuses.Contains(status)) throw new ArgumentException("Trạng thái hoặc mức ưu tiên không hợp lệ.");
        if(Count("SELECT COUNT(*) FROM projects WHERE id=$p AND (status='Đang hoạt động' OR id=(SELECT project_id FROM tasks WHERE id=$i))",("$p",projectId),("$i",id))==0) throw new ArgumentException("Dự án không khả dụng.");
        if(Count("SELECT COUNT(*) FROM accounts WHERE id=$a AND (active=1 OR id=(SELECT assignee_id FROM tasks WHERE id=$i))",("$a",assigneeId),("$i",id))==0) throw new ArgumentException("Người phụ trách không khả dụng.");
        Execute(id==0?"INSERT INTO tasks(title,description,project_id,assignee_id,priority,status,start_date,due_date) VALUES($t,$d,$p,$a,$r,$s,$b,$e)":"UPDATE tasks SET title=$t,description=$d,project_id=$p,assignee_id=$a,priority=$r,status=$s,start_date=$b,due_date=$e WHERE id=$i",("$t",title),("$d",description.Trim()),("$p",projectId),("$a",assigneeId),("$r",priority),("$s",status),("$b",Date(start)),("$e",Date(due)),("$i",id));
    }
    public void UpdateStatus(Account actor,int id,string status)
    {
        var user=Current(actor);
        if(!Options.Statuses.Contains(status)) throw new ArgumentException("Trạng thái không hợp lệ.");
        if(Execute("UPDATE tasks SET status=$s WHERE id=$i AND ($admin=1 OR assignee_id=$u)",("$s",status),("$i",id),("$admin",user.IsAdmin?1:0),("$u",user.Id))==0) throw new InvalidOperationException("Không tìm thấy công việc hoặc không có quyền cập nhật.");
    }
    public void DeleteTask(Account actor,int id) { RequireAdmin(actor); Execute("DELETE FROM tasks WHERE id=$i",("$i",id)); }
    public void SaveAccount(Account actor,int id,string username,string name,string role,bool active,string password)
    {
        RequireAdmin(actor); username=username.Trim(); name=name.Trim();
        if(username.Length<3||username.Any(char.IsWhiteSpace)||name.Length==0) throw new ArgumentException("Tên đăng nhập tối thiểu 3 ký tự, không có khoảng trắng; họ tên không được trống.");
        if(role!="ADMIN"&&role!="MEMBER") throw new ArgumentException("Vai trò không hợp lệ.");
        if(id==actor.Id&&(!active||role!="ADMIN")) throw new ArgumentException("Không thể tự khóa hoặc hạ quyền tài khoản đang đăng nhập.");
        if(Count("SELECT COUNT(*) FROM accounts WHERE username=$u AND id<>$i",("$u",username),("$i",id))>0) throw new ArgumentException("Tên đăng nhập đã tồn tại.");
        if((id==0||password.Length>0)&&password.Length<8) throw new ArgumentException("Mật khẩu tối thiểu 8 ký tự.");
        if(id==0) Execute("INSERT INTO accounts(username,full_name,password_hash,role,active) VALUES($u,$n,$p,$r,$a)",("$u",username),("$n",name),("$p",Hash(password)),("$r",role),("$a",active?1:0));
        else if(password.Length>0) Execute("UPDATE accounts SET username=$u,full_name=$n,password_hash=$p,role=$r,active=$a WHERE id=$i",("$u",username),("$n",name),("$p",Hash(password)),("$r",role),("$a",active?1:0),("$i",id));
        else Execute("UPDATE accounts SET username=$u,full_name=$n,role=$r,active=$a WHERE id=$i",("$u",username),("$n",name),("$r",role),("$a",active?1:0),("$i",id));
    }
    public void ChangePassword(Account actor,string oldPassword,string newPassword)
    {
        var user=Current(actor);
        if(Login(user.Username,oldPassword)==null) throw new ArgumentException("Mật khẩu hiện tại không đúng.");
        if(newPassword.Length<8) throw new ArgumentException("Mật khẩu mới tối thiểu 8 ký tự.");
        Execute("UPDATE accounts SET password_hash=$p WHERE id=$i",("$p",Hash(newPassword)),("$i",user.Id));
    }
}
