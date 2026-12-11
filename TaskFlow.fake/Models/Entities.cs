namespace TaskFlow.Models;

public sealed record Account(int Id, string Username, string FullName, string Role, bool Active)
{
    public bool IsAdmin => Role == "ADMIN";
    public string RoleLabel => IsAdmin ? "Quản lý" : "Nhân viên";
    public override string ToString() => FullName;
}
public sealed record Project(int Id, string Name, string Description, string Status)
{
    public override string ToString() => Name;
}
public sealed record WorkItem(int Id, string Title, string Description, int ProjectId,
    string ProjectName, int AssigneeId, string AssigneeName, string Priority, string Status,
    DateTime StartDate, DateTime DueDate)
{
    public bool IsOverdue => Status != "Hoàn thành" && DueDate.Date < DateTime.Today;
}
public static class Options
{
    public static readonly string[] Statuses = { "Chưa bắt đầu", "Đang thực hiện", "Hoàn thành" };
    public static readonly string[] Priorities = { "Thấp", "Trung bình", "Cao", "Khẩn cấp" };
    public static readonly string[] ProjectStatuses = { "Đang hoạt động", "Tạm dừng", "Hoàn thành" };
}
