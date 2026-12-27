using System.Drawing;
using System.Windows.Forms;

namespace Kaiz;

sealed class TempWindow : Form
{
    readonly ListBox list=new();
    readonly Label status=new();
    readonly Button clean;
    readonly List<(string Path,long Size,DateTime Modified)> files=new();
    public TempWindow()
    {
        Text="Kaiz | Temporários"; ClientSize=new Size(760,490); BackColor=Terminal.Bg;
        Font=Terminal.Mono(11); FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false;
        StartPosition=FormStartPosition.CenterParent;
        Terminal.Label(this,"[ MANUTENÇÃO / TEMPORÁRIOS ]",24,20,710,30,14,Terminal.Pink);
        Terminal.Label(this,"Arquivos temporários do usuário com mais de 7 dias.",24,58,710,28,10,Terminal.Dim);
        Terminal.Button(this,"[ 1 ] Analisar",24,100,190,40,(_,_)=>Analyze());
        clean=Terminal.Button(this,"[ 2 ] Limpar seleção",230,100,230,40,(_,_)=>Clean());
        clean.Enabled=false;
        list.Location=new Point(24,158); list.Size=new Size(712,250);
        list.BackColor=Terminal.Panel; list.ForeColor=Terminal.Text; list.SelectionMode=SelectionMode.MultiExtended;
        Controls.Add(list);
        status.Location=new Point(24,430); status.Size=new Size(712,45); status.ForeColor=Terminal.Cyan;
        status.Text="Pronto para analisar."; Controls.Add(status);
    }
    void Analyze()
    {
        files.Clear(); list.Items.Clear(); clean.Enabled=false;
        try
        {
            var dir=new DirectoryInfo(Path.GetTempPath());
            if((dir.Attributes & FileAttributes.ReparsePoint)!=0) throw new IOException("Pasta temporária é um vínculo.");
            foreach(var f in dir.EnumerateFiles())
            {
                try
                {
                    if((f.Attributes & (FileAttributes.ReparsePoint|FileAttributes.System|FileAttributes.ReadOnly))!=0 ||
                        f.LastWriteTimeUtc>DateTime.UtcNow.AddDays(-7)) continue;
                    files.Add((f.FullName,f.Length,f.LastWriteTimeUtc));
                    list.Items.Add($"{f.Name}  ·  {f.Length/1024.0:F1} KB");
                    list.SetSelected(list.Items.Count-1,true);
                }
                catch(IOException) {} catch(UnauthorizedAccessException) {}
            }
            status.Text=$"{files.Count} arquivos encontrados.";
            clean.Enabled=files.Count>0;
        }
        catch(Exception e) { status.Text="Falha: "+e.Message; }
    }
    void Clean()
    {
        var selected=list.SelectedIndices.Cast<int>().Select(i=>files[i]).ToList();
        if(selected.Count==0) return;
        if(MessageBox.Show(this,$"Excluir permanentemente {selected.Count} arquivos?","Confirmar limpeza",
            MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes) return;
        int deleted=0,skipped=0;
        foreach(var c in selected)
        {
            try
            {
                var f=new FileInfo(c.Path);
                if(!f.Exists || (f.Attributes & (FileAttributes.ReparsePoint|FileAttributes.System|FileAttributes.ReadOnly))!=0 ||
                    f.Length!=c.Size || f.LastWriteTimeUtc!=c.Modified || f.LastWriteTimeUtc>DateTime.UtcNow.AddDays(-7))
                { skipped++; continue; }
                f.Delete(); deleted++;
            }
            catch(IOException) { skipped++; } catch(UnauthorizedAccessException) { skipped++; }
        }
        files.Clear(); list.Items.Clear(); clean.Enabled=false;
        status.Text=$"{deleted} excluídos · {skipped} ignorados.";
    }
}
