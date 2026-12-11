using System.Drawing;
using System.Windows.Forms;

namespace TaskFlow.UI;
internal static class Theme
{
    public static readonly Color Navy = Color.FromArgb(20, 30, 53), Blue = Color.FromArgb(53, 92, 225), Background = Color.FromArgb(242, 245, 251), Ink = Color.FromArgb(29, 42, 65), Muted = Color.FromArgb(102, 115, 137), Line = Color.FromArgb(224, 230, 240), Green = Color.FromArgb(19, 135, 95), Red = Color.FromArgb(192, 52, 66);
    public static Font Font(float size=10, FontStyle style=FontStyle.Regular) => new("Segoe UI",size,style);
    public static Label Label(string text,float size=10, bool bold=false,Color? color=null) => new() { Text=text,AutoSize=true,Font=Font(size,bold?FontStyle.Bold:FontStyle.Regular),ForeColor=color??Ink,Margin=new Padding(0,0,0,5) };
    public static Button Button(string text,EventHandler click,bool primary=true,int width=120) {
        var b=new Button { Text=text,Width=width,Height=36,FlatStyle=FlatStyle.Flat,BackColor=primary?Blue:Color.White,ForeColor=primary?Color.White:Ink,Font=Font(10,FontStyle.Bold),Cursor=Cursors.Hand,Margin=new Padding(0,0,8,0) };
        b.FlatAppearance.BorderSize=primary?0:1;b.FlatAppearance.BorderColor=Line;b.Click+=click;return b;
    }
    public static TextBox TextBox(string text="",bool multiline=false) => new() { Text=text,Font=Font(10),Multiline=multiline,Dock=DockStyle.Fill,BorderStyle=BorderStyle.FixedSingle,ScrollBars=multiline?ScrollBars.Vertical:ScrollBars.None };
    public static ComboBox Combo(IEnumerable<object> items) { var c=new ComboBox { DropDownStyle=ComboBoxStyle.DropDownList,Font=Font(10),Dock=DockStyle.Fill }; c.Items.AddRange(items.ToArray()); if(c.Items.Count>0)c.SelectedIndex=0;return c; }
    public static DataGridView Grid(params (string,int)[] cols) {
        var g=new DataGridView { Dock=DockStyle.Fill,BackgroundColor=Color.White,BorderStyle=BorderStyle.None,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,RowHeadersVisible=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,MultiSelect=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,EnableHeadersVisualStyles=false,CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal,GridColor=Line,ColumnHeadersHeight=40,ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing,RowTemplate={Height=42} };
        g.ColumnHeadersDefaultCellStyle=new DataGridViewCellStyle { BackColor=Color.FromArgb(231,237,248),ForeColor=Ink,Font=Font(9,FontStyle.Bold),Padding=new Padding(7,0,0,0),SelectionBackColor=Color.FromArgb(231,237,248),SelectionForeColor=Ink };
        g.DefaultCellStyle=new DataGridViewCellStyle { BackColor=Color.White,ForeColor=Ink,Font=Font(10),Padding=new Padding(7,0,0,0),SelectionBackColor=Color.FromArgb(220,230,255),SelectionForeColor=Ink };
        g.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(248,250,253);
        foreach(var (title,weight) in cols) g.Columns.Add(new DataGridViewTextBoxColumn { HeaderText=title,FillWeight=weight,MinimumWidth=45,SortMode=DataGridViewColumnSortMode.NotSortable });
        return g;
    }
    public static void Error(IWin32Window owner,Exception ex) => MessageBox.Show(owner,ex.Message,"TaskFlow",MessageBoxButtons.OK,MessageBoxIcon.Warning);
}
