using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Kaiz;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using(var splash=new Splash()) splash.ShowDialog();
        using var dashboard=new Dashboard();
        Application.Run(dashboard);
    }
}

static class Terminal
{
    public static readonly Color Bg=Color.FromArgb(15,17,20), Panel=Color.FromArgb(22,24,29);
    public static readonly Color Cyan=Color.FromArgb(35,218,245), Pink=Color.FromArgb(245,43,179);
    public static readonly Color Red=Color.FromArgb(255,75,86), RedPanel=Color.FromArgb(37,17,23);
    public static readonly Color Text=Color.FromArgb(220,224,231), Dim=Color.FromArgb(145,153,168);
    public static Font Mono(float size,FontStyle style=FontStyle.Regular) => new("Consolas",size,style);
    public static Label Label(Control parent,string text,int x,int y,int w,int h,float size,Color color)
    {
        var l=new Label { Text=text,Location=new Point(x,y),Size=new Size(w,h),Font=Mono(size),
            ForeColor=color,BackColor=Color.Transparent,AutoEllipsis=true };
        parent.Controls.Add(l); return l;
    }
    public static void Logo(Graphics g,Rectangle r,string title,float size)
    {
        g.SmoothingMode=SmoothingMode.AntiAlias;
        using var letters=new GraphicsPath();
        using var family=new FontFamily("Consolas");
        letters.AddString(title,family,(int)(FontStyle.Bold|FontStyle.Italic),size,PointF.Empty,StringFormat.GenericTypographic);
        var bounds=letters.GetBounds();
        float scale=Math.Min((r.Width-12)/bounds.Width,(r.Height-12)/bounds.Height);
        using var transform=new Matrix();
        transform.Translate(-bounds.X,-bounds.Y,MatrixOrder.Append);
        transform.Scale(scale,scale,MatrixOrder.Append);
        transform.Translate(r.X+(r.Width-bounds.Width*scale)/2,r.Y+(r.Height-bounds.Height*scale)/2,MatrixOrder.Append);
        letters.Transform(transform);
        using var inside=new SolidBrush(Bg);
        g.FillPath(inside,letters);
        using var brush=new LinearGradientBrush(r,Cyan,Pink,0f);
        using var outline=new Pen(brush,1.6f) { LineJoin=LineJoin.Round };
        g.DrawPath(outline,letters);
    }
    public static Button Button(Control parent,string text,int x,int y,int w,int h,EventHandler click)
    {
        var b=new Button { Text=text,Location=new Point(x,y),Size=new Size(w,h),FlatStyle=FlatStyle.Flat,
            BackColor=Panel,ForeColor=Text,Font=Mono(11),Cursor=Cursors.Hand };
        b.FlatAppearance.BorderColor=Color.FromArgb(47,51,65);
        b.FlatAppearance.MouseOverBackColor=Color.FromArgb(36,39,52);
        b.Click+=click; parent.Controls.Add(b); return b;
    }
    public static Form Window(string title,Size size)
    {
        return new Form { Text=title,ClientSize=size,BackColor=Bg,ForeColor=Text,Font=Mono(11),
            StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedSingle,MaximizeBox=false };
    }
    public static Button RedButton(Control parent,string text,int x,int y,int w,int h,EventHandler click)
    {
        var b=Button(parent,text,x,y,w,h,click);
        b.BackColor=Color.FromArgb(62,23,32);
        b.ForeColor=Color.FromArgb(255,219,221);
        b.FlatAppearance.BorderColor=Color.FromArgb(145,42,56);
        b.FlatAppearance.MouseOverBackColor=Color.FromArgb(100,32,45);
        b.FlatAppearance.MouseDownBackColor=Color.FromArgb(130,36,49);
        return b;
    }
}

sealed class Splash : Form
{
    readonly System.Windows.Forms.Timer timer=new() { Interval=30 };
    readonly System.Diagnostics.Stopwatch watch=new();
    float progress;
    public Splash()
    {
        Text="Kaiz"; ClientSize=new Size(720,340); BackColor=Terminal.Bg;
        FormBorderStyle=FormBorderStyle.None; StartPosition=FormStartPosition.CenterScreen;
        DoubleBuffered=true; ShowInTaskbar=true;
        Shown+=(_,_)=>{ watch.Start(); timer.Start(); };
        timer.Tick+=(_,_)=>{ progress=Math.Min(1,watch.ElapsedMilliseconds/5000f); Invalidate(); if(progress>=1) { timer.Stop(); Close(); } };
        FormClosed+=(_,_)=>timer.Dispose();
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g=e.Graphics; g.SmoothingMode=SmoothingMode.AntiAlias;
        using var grid=new Pen(Color.FromArgb(24,41,50));
        for(int x=0;x<Width;x+=32) g.DrawLine(grid,x,0,x,Height);
        for(int y=0;y<Height;y+=32) g.DrawLine(grid,0,y,Width,y);
        using var frame=new Pen(Terminal.Cyan);
        g.DrawRectangle(frame,1,1,Width-3,Height-3);
        Terminal.Logo(g,new Rectangle(80,42,560,140),"KAIZ",110);
        using var sweep=new Pen(Color.FromArgb(120,Terminal.Cyan));
        int sweepX=2+(int)((Width-4)*((progress*2)%1));
        g.DrawLine(sweep,sweepX,15,sweepX,30);
        using var font=Terminal.Mono(12);
        using var ink=new SolidBrush(Terminal.Text);
        g.DrawString("KAIZ ESTÁ SENDO EXECUTADO",font,ink,185,196);
        var track=new Rectangle(90,241,540,9);
        using var back=new SolidBrush(Color.FromArgb(40,45,58)); g.FillRectangle(back,track);
        if(progress>0)
        {
            using var fill=new LinearGradientBrush(track,Terminal.Cyan,Terminal.Pink,0f);
            g.FillRectangle(fill,track.X,track.Y,(int)(track.Width*progress),track.Height);
        }
        using var dim=new SolidBrush(Terminal.Dim);
        g.DrawString($"Inicializando módulos... {(int)(progress*100)}%",font,dim,90,270);
        base.OnPaint(e);
    }
}

sealed class LogoStrip : Control
{
    public LogoStrip() { DoubleBuffered=true; BackColor=Terminal.Bg; }
    protected override void OnPaint(PaintEventArgs e) => Terminal.Logo(e.Graphics,ClientRectangle,"KAIZ",70);
}

sealed class Dashboard : Form
{
    [StructLayout(LayoutKind.Sequential)]
    struct MemoryStatus { public uint Length,Load; public ulong TotalPhys,AvailPhys,TotalPage,AvailPage,TotalVirtual,AvailVirtual,Extended; }
    [StructLayout(LayoutKind.Sequential)]
    struct FileTime { public uint Low,High; public readonly ulong Value=>((ulong)High<<32)|Low; }
    [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx(ref MemoryStatus status);
    [DllImport("kernel32.dll")] static extern bool GetSystemTimes(out FileTime idle,out FileTime kernel,out FileTime user);
    [DllImport("psapi.dll")] static extern bool EmptyWorkingSet(IntPtr process);
    readonly System.Windows.Forms.Timer timer=new() { Interval=2000 };
    readonly Label cpu=new(),ram=new(),disk=new(),message=new();
    readonly GamePriorities priorities=new();
    ulong lastIdle,lastKernel,lastUser;
    bool sampled;
    public Dashboard()
    {
        Text="Kaiz | Otimizador"; ClientSize=new Size(940,671); BackColor=Terminal.Bg;
        Font=Terminal.Mono(11); StartPosition=FormStartPosition.CenterScreen;
        FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false;
        var logo=new LogoStrip { Location=new Point(30,12),Size=new Size(340,98) }; Controls.Add(logo);
        var version=typeof(Program).Assembly.GetName().Version?.ToString()??"local";
        Terminal.Label(this,$"WINDOWS PERFORMANCE TOOL  |  v{version}",44,112,570,25,10,Terminal.Dim);
        Terminal.Label(this,"● SISTEMA ATIVO",740,43,180,28,11,Terminal.Cyan);
        var line=new Panel { Location=new Point(32,150),Size=new Size(876,1),BackColor=Color.FromArgb(58,52,74) }; Controls.Add(line);
        Terminal.Label(this,"[ MONITORAMENTO ]",32,164,400,28,12,Terminal.Pink);
        Metric("CPU",32,cpu); Metric("RAM",326,ram); Metric("DISCO",620,disk);
        var optimization=new Panel { Location=new Point(24,258),Size=new Size(892,268),BackColor=Terminal.RedPanel };
        optimization.Paint+=(_,e)=>
        {
            using var pen=new Pen(Color.FromArgb(125,39,52));
            e.Graphics.DrawRectangle(pen,0,0,optimization.Width-1,optimization.Height-1);
        };
        Controls.Add(optimization);
        Terminal.Label(optimization,"[ MENU DE OTIMIZAÇÃO ]",8,9,500,28,12,Terminal.Red);
        Terminal.RedButton(optimization,"[ 1 ]  Otimizar jogos",8,46,420,46,(_,_)=>OpenGames());
        Terminal.RedButton(optimization,"[ 2 ]  Limpar memória",464,46,420,46,(_,_)=>{ using var window=new MemoryWindow(CleanMemory); window.ShowDialog(this); });
        Terminal.RedButton(optimization,"[ 3 ]  Temporários",8,102,420,46,(_,_)=>OpenTemp());
        Terminal.RedButton(optimization,"[ 4 ]  Atualizar dados",464,102,420,46,(_,_)=>UpdateMetrics());
        Terminal.RedButton(optimization,"[ 5 ]  Restaurar prioridades",8,158,420,46,(_,_)=>{ priorities.Restore(); message.Text="Prioridades dos jogos restauradas."; });
        Terminal.RedButton(optimization,"[ 7 ]  Otimizar Windows",464,158,420,46,(_,_)=>{ using var f=new WindowsOptionsWindow(); f.ShowDialog(this); });
        Terminal.RedButton(optimization,"[ 6 ]  Fechar Kaiz",8,214,876,46,(_,_)=>Close());
        Terminal.Label(this,"────────────────────────────────────────────────────────────────────────────",32,533,876,25,10,Terminal.Dim);
        Terminal.Label(this,"Escolha uma opção:",32,569,220,30,11,Terminal.Cyan);
        var input=new TextBox { Location=new Point(254,565),Size=new Size(94,30),
            BackColor=Terminal.Panel,ForeColor=Terminal.Red,BorderStyle=BorderStyle.FixedSingle,
            Font=Terminal.Mono(14,FontStyle.Bold),MaxLength=1,TabIndex=0 };
        Controls.Add(input);
        Terminal.Label(this,"Pressione Enter para executar",365,569,440,30,10,Terminal.Dim);
        message=Terminal.Label(this,"Aguardando opção de 1 a 7.",32,613,876,35,11,Terminal.Cyan);
        input.KeyPress+=(_,e)=>{ if(!char.IsControl(e.KeyChar) && (e.KeyChar<'1' || e.KeyChar>'7')) e.Handled=true; };
        input.KeyDown+=(_,e)=>
        {
            if(e.KeyCode!=Keys.Enter) return;
            e.SuppressKeyPress=true;
            string choice=input.Text.Trim();
            input.Clear();
            if(choice.Length!=1 || choice[0]<'1' || choice[0]>'7')
            { message.Text="Digite um número de 1 a 7 e pressione Enter."; return; }
            var button=optimization.Controls.OfType<Button>()
                .FirstOrDefault(b=>b.Text.StartsWith("[ "+choice+" ]",StringComparison.Ordinal));
            if(button==null) { message.Text="Opção indisponível."; return; }
            button.PerformClick();
            if(!IsDisposed) input.Focus();
        };
        timer.Tick+=(_,_)=>{ UpdateMetrics(); priorities.Check(); };
        Shown+=(_,_)=>{ UpdateMetrics(); timer.Start(); input.Focus(); };
        FormClosed+=(_,_)=>{ timer.Dispose(); priorities.Restore(); };
    }
    void Metric(string title,int x,Label value)
    {
        Terminal.Label(this,title,x,201,90,26,10,Terminal.Dim);
        value.Location=new Point(x+92,199); value.Size=new Size(170,30); value.ForeColor=Terminal.Cyan; value.Font=Terminal.Mono(13,FontStyle.Bold); Controls.Add(value);
        var p=new Panel { Location=new Point(x,237),Size=new Size(260,4),BackColor=Color.FromArgb(43,47,61) };
        Controls.Add(p);
        value.Tag=p;
    }
    void SetMetric(Label label,int percent)
    {
        label.Text=percent+"%";
        if(label.Tag is Panel p)
        {
            if(p.Controls.Count==0) p.Controls.Add(new Panel { BackColor=Terminal.Cyan,Location=Point.Empty,Height=4 });
            p.Controls[0].Width=(int)(p.Width*percent/100.0);
        }
    }
    void UpdateMetrics()
    {
        if(GetSystemTimes(out var i,out var k,out var u))
        {
            if(sampled)
            {
                ulong total=(k.Value-lastKernel)+(u.Value-lastUser);
                SetMetric(cpu,total==0?0:Math.Clamp((int)Math.Round(100*(1-(i.Value-lastIdle)/(double)total)),0,100));
            }
            else cpu.Text="Medindo";
            lastIdle=i.Value; lastKernel=k.Value; lastUser=u.Value; sampled=true;
        }
        var m=new MemoryStatus { Length=(uint)Marshal.SizeOf<MemoryStatus>() };
        if(GlobalMemoryStatusEx(ref m)) SetMetric(ram,(int)Math.Min(m.Load,100u));
        try
        {
            var d=new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory)!);
            SetMetric(disk,Math.Clamp((int)Math.Round(100.0*(d.TotalSize-d.AvailableFreeSpace)/d.TotalSize),0,100));
        }
        catch { disk.Text="N/D"; }
    }
    void CleanMemory()
    {
        using var process=System.Diagnostics.Process.GetCurrentProcess();
        process.Refresh();
        long before=process.WorkingSet64;
        GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
        bool trimmed=EmptyWorkingSet(process.Handle);
        process.Refresh();
        long after=process.WorkingSet64;
        message.Text=$"Memória do Kaiz revisada. Variação do conjunto de trabalho: {(after-before)/1024.0:F0} KB.";
        UpdateMetrics();
        MessageBox.Show(this,(trimmed?"O Windows recebeu a solicitação de redução do conjunto de trabalho do Kaiz. ":"A redução do conjunto de trabalho não foi concluída. ")+
            "A limpeza se aplica ao próprio Kaiz. O Windows gerencia a RAM dos demais programas.",
            "Limpeza de memória",MessageBoxButtons.OK,MessageBoxIcon.Information);
    }
    void OpenGames() { using var f=new GamesWindow(priorities); f.ShowDialog(this); }
    void OpenTemp() { using var f=new TempWindow(); f.ShowDialog(this); }
}
