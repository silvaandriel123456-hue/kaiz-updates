using System.Diagnostics;
using System.Drawing;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Kaiz;

sealed class WindowsOptionsWindow : Form
{
    readonly ListBox options=new();
    readonly TextBox input=new();
    readonly Label status=new();
    readonly string[] names={
        "Energia: desempenho máximo",
        "Efeitos visuais",
        "Aplicativos em segundo plano",
        "Serviços do Windows",
        "Menu Iniciar",
        "Preferências de CPU e GPU",
        "Modo de Jogo",
        "Cache e armazenamento",
        "Telemetria",
        "Xbox Game Bar",
        "Restaurar plano de energia"
    };
    public WindowsOptionsWindow()
    {
        Text="Kaiz | Otimizar Windows"; ClientSize=new Size(820,610); BackColor=Terminal.Bg;
        Font=Terminal.Mono(11); FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false;
        StartPosition=FormStartPosition.CenterParent;
        Terminal.Label(this,"[ OTIMIZAR WINDOWS ]",24,18,770,34,16,Terminal.Red);
        Terminal.Label(this,"Escolha uma opção para ver ou aplicar o ajuste.",24,56,770,28,10,Terminal.Dim);
        options.Location=new Point(24,94); options.Size=new Size(772,280);
        options.BackColor=Terminal.Panel; options.ForeColor=Terminal.Text;
        for(int i=0;i<names.Length;i++) options.Items.Add($"[ {i+1,2} ]  {names[i]}");
        options.SelectedIndex=0; Controls.Add(options);
        Terminal.Label(this,"Escolha uma opção:",24,394,220,30,11,Terminal.Cyan);
        input.Location=new Point(245,389); input.Size=new Size(75,32); input.MaxLength=2;
        input.BackColor=Terminal.Panel; input.ForeColor=Terminal.Red; input.Font=Terminal.Mono(14);
        Controls.Add(input);
        Terminal.RedButton(this,"Executar",337,386,155,40,(_,_)=>ExecuteNumber());
        Terminal.Button(this,"Fechar",510,386,150,40,(_,_)=>Close());
        status.Location=new Point(24,448); status.Size=new Size(772,130); status.ForeColor=Terminal.Cyan;
        status.Text="Digite de 1 a 11 e pressione Enter. Você também pode selecionar na lista e dar dois cliques.";
        Controls.Add(status);
        input.KeyPress+=(_,e)=>{ if(!char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar)) e.Handled=true; };
        input.KeyDown+=(_,e)=>{ if(e.KeyCode==Keys.Enter) { e.SuppressKeyPress=true; ExecuteNumber(); } };
        options.DoubleClick+=(_,_)=>{ if(options.SelectedIndex>=0) Execute(options.SelectedIndex+1); };
        Shown+=(_,_)=>input.Focus();
    }
    void ExecuteNumber()
    {
        if(!int.TryParse(input.Text,out int n) || n<1 || n>names.Length)
        { status.Text="Digite um número de 1 a 11."; input.SelectAll(); return; }
        input.Clear(); options.SelectedIndex=n-1; Execute(n); input.Focus();
    }
    bool Open(string target,string? success=null)
    {
        try
        {
            Process.Start(new ProcessStartInfo(target) { UseShellExecute=true });
            status.Text=success??"Página do Windows aberta. Confira as opções disponíveis no seu dispositivo.";
            return true;
        }
        catch(Exception e) when(e is System.ComponentModel.Win32Exception or InvalidOperationException)
        { status.Text="Não foi possível abrir esta página: "+e.Message; return false; }
    }
    void Execute(int n)
    {
        switch(n)
        {
            case 1:
                if(MessageBox.Show(this,"Criar e ativar o plano de desempenho máximo? Pode aumentar o consumo e o calor.",
                    "Confirmar energia",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes) return;
                try { status.Text=PowerPlans.Enable(); }
                catch(Exception e) when(e is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception or InvalidOperationException)
                { status.Text="Não foi possível ativar o plano: "+e.Message; }
                break;
            case 2: Open("ms-settings:easeofaccess-visualeffects"); break;
            case 3: Open("ms-settings:appsfeatures"); break;
            case 4:
                status.Text="O Kaiz não desativa serviços automaticamente. A função de cada serviço depende do Windows e dos programas instalados.";
                break;
            case 5: Open("ms-settings:personalization-start"); break;
            case 6:
                Open("ms-settings:display-advancedgraphics","Preferências gráficas abertas. Para CPU, use Otimizar jogos no menu principal."); break;
            case 7: Open("ms-settings:gaming-gamemode"); break;
            case 8:
                using(var temp=new TempWindow()) temp.ShowDialog(this);
                if(MessageBox.Show(this,"Abrir Armazenamento para revisar arquivos temporários do Windows?",
                    "Armazenamento",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes) Open("ms-settings:storagesense");
                break;
            case 9:
                status.Text="A alteração de telemetria não está disponível no Kaiz.";
                break;
            case 10:
                if(ChoiceDialog.Ask(this,"Deseja realmente desativar Xbox Game Bar?","Abrir as configurações do Xbox Game Bar para revisar a opção?"))
                {
                    Open("ms-settings:gaming-gamebar","Confira a opção do Xbox Game Bar nas configurações do Windows.");
                }
                else status.Text="Cancelado. Nenhuma alteração foi feita.";
                break;
            case 11:
                try { status.Text=PowerPlans.Restore(); }
                catch(Exception e) when(e is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception or InvalidOperationException)
                { status.Text="Não foi possível restaurar: "+e.Message; }
                break;
        }
    }
}

sealed class ChoiceDialog : Form
{
    public static bool Ask(IWin32Window owner,string title,string description)
    {
        using var d=new ChoiceDialog(title,description);
        return d.ShowDialog(owner)==DialogResult.Yes;
    }
    ChoiceDialog(string title,string description)
    {
        Text="AVISO"; ClientSize=new Size(650,260); BackColor=Terminal.RedPanel;
        Font=Terminal.Mono(11); FormBorderStyle=FormBorderStyle.FixedDialog; MaximizeBox=false; MinimizeBox=false;
        StartPosition=FormStartPosition.CenterParent;
        Terminal.Label(this,"[ AVISO ]",22,14,600,30,15,Terminal.Red);
        Terminal.Label(this,title,22,53,610,30,12,Terminal.Text);
        Terminal.Label(this,description,22,85,610,28,10,Terminal.Dim);
        Terminal.RedButton(this,"1  Sim",22,120,285,38,(_,_)=>{ DialogResult=DialogResult.Yes; Close(); });
        Terminal.Button(this,"2  Não",329,120,285,38,(_,_)=>{ DialogResult=DialogResult.No; Close(); });
        Terminal.Label(this,"Digite 1 ou 2 e pressione Enter:",22,178,345,30,10,Terminal.Cyan);
        var input=new TextBox { Location=new Point(369,175),Size=new Size(65,30),MaxLength=1,
            BackColor=Terminal.Panel,ForeColor=Terminal.Text,Font=Terminal.Mono(13) };
        Controls.Add(input);
        input.KeyPress+=(_,e)=>{ if(!char.IsControl(e.KeyChar) && e.KeyChar!='1' && e.KeyChar!='2') e.Handled=true; };
        input.KeyDown+=(_,e)=>
        {
            if(e.KeyCode!=Keys.Enter) return;
            e.SuppressKeyPress=true;
            if(input.Text=="1" || input.Text=="2") { DialogResult=input.Text=="1"?DialogResult.Yes:DialogResult.No; Close(); }
        };
        Shown+=(_,_)=>input.Focus();
    }
}

static class PowerPlans
{
    record Saved(string Original,string Kaiz);
    static readonly string StatePath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Kaiz","power-plan.json");
    static readonly Regex GuidPattern=new(@"[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}");
    static string Run(params string[] args)
    {
        var start=new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"powercfg.exe"))
        { UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true };
        foreach(var arg in args) start.ArgumentList.Add(arg);
        using var p=Process.Start(start)??throw new InvalidOperationException("Falha ao iniciar powercfg.");
        var output=p.StandardOutput.ReadToEndAsync(); var error=p.StandardError.ReadToEndAsync();
        if(!p.WaitForExit(15000)) throw new InvalidOperationException("O Windows demorou para responder.");
        string text=output.GetAwaiter().GetResult(),err=error.GetAwaiter().GetResult();
        if(p.ExitCode!=0) throw new InvalidOperationException(string.IsNullOrWhiteSpace(err)?text.Trim():err.Trim());
        return text;
    }
    static string Extract(string text)
    {
        var m=GuidPattern.Match(text);
        return m.Success?m.Value:throw new InvalidOperationException("O Windows não retornou um identificador de plano.");
    }
    static Saved? Load() => File.Exists(StatePath)?JsonSerializer.Deserialize<Saved>(File.ReadAllText(StatePath)):null;
    public static string Enable()
    {
        string current=Extract(Run("/getactivescheme"));
        var saved=Load();
        string plan;
        if(saved!=null && Guid.TryParse(saved.Kaiz,out _) && Run("/list").Contains(saved.Kaiz,StringComparison.OrdinalIgnoreCase))
            plan=saved.Kaiz;
        else
            plan=Extract(Run("/duplicatescheme","e9a42b02-d5df-448d-aa00-03f14749eb61"));
        string original=saved!=null && string.Equals(current,plan,StringComparison.OrdinalIgnoreCase) &&
            Guid.TryParse(saved.Original,out _)?saved.Original:current;
        Directory.CreateDirectory(Path.GetDirectoryName(StatePath)!);
        File.WriteAllText(StatePath,JsonSerializer.Serialize(new Saved(original,plan)));
        Run("/changename",plan,"Kaiz - Desempenho maximo");
        Run("/setactive",plan);
        return "Plano Kaiz de desempenho máximo ativado. Use a opção 11 para restaurar o plano anterior.";
    }
    public static string Restore()
    {
        var saved=Load();
        if(saved==null || !Guid.TryParse(saved.Original,out _)) return "Nenhum plano anterior registrado.";
        Run("/setactive",saved.Original);
        return "Plano de energia anterior restaurado.";
    }
}
