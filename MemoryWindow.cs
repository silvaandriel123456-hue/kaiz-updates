using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Kaiz;

sealed class MemoryWindow : Form
{
    [DllImport("psapi.dll")] static extern bool EmptyWorkingSet(IntPtr process);
    readonly CheckedListBox apps=new();
    readonly Label status=new();
    readonly List<Process> processes=new();
    public MemoryWindow(Action cleanOwn)
    {
        Text="Kaiz | Limpar memória"; ClientSize=new Size(760,500); BackColor=Terminal.Bg;
        Font=Terminal.Mono(11); StartPosition=FormStartPosition.CenterParent;
        FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false;
        Terminal.Label(this,"[ MEMÓRIA RAM ]",24,18,710,32,15,Terminal.Pink);
        Terminal.Label(this,"Selecione aplicativos abertos para reduzir seu conjunto de trabalho.",24,56,710,28,10,Terminal.Dim);
        Terminal.Label(this,"Os dados podem voltar à RAM e o aplicativo pode ficar lento por instantes.",24,82,710,28,10,Terminal.Dim);
        apps.Location=new Point(24,120); apps.Size=new Size(712,275);
        apps.BackColor=Terminal.Panel; apps.ForeColor=Terminal.Text; apps.CheckOnClick=true;
        Controls.Add(apps);
        Terminal.Button(this,"Limpar Kaiz",24,410,175,38,(_,_)=>cleanOwn());
        Terminal.Button(this,"Limpar selecionados",215,410,250,38,(_,_)=>Trim());
        status.Location=new Point(24,460); status.Size=new Size(710,32); status.ForeColor=Terminal.Cyan;
        status.Text="Nenhum aplicativo selecionado."; Controls.Add(status);
        foreach(var p in Process.GetProcesses())
        {
            bool keep=false;
            try
            {
                if(p.Id==Environment.ProcessId || p.MainWindowHandle==IntPtr.Zero) continue;
                string description=$"{p.ProcessName}  ·  {p.WorkingSet64/1048576.0:F0} MB";
                processes.Add(p); apps.Items.Add(description); keep=true;
            }
            catch(Exception e) when(e is System.ComponentModel.Win32Exception or InvalidOperationException) {}
            finally { if(!keep) p.Dispose(); }
        }
        FormClosed+=(_,_)=>{ foreach(var p in processes) p.Dispose(); };
    }
    void Trim()
    {
        if(apps.CheckedIndices.Count==0) { status.Text="Selecione pelo menos um aplicativo."; return; }
        if(MessageBox.Show(this,"Reduzir o conjunto de trabalho dos aplicativos selecionados? Isso pode causar lentidão temporária.",
            "Confirmar",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes) return;
        int ok=0,failed=0;
        foreach(int i in apps.CheckedIndices.Cast<int>().ToArray())
        {
            try
            {
                var p=processes[i];
                if(p.HasExited || !EmptyWorkingSet(p.Handle)) failed++;
                else ok++;
            }
            catch(Exception e) when(e is System.ComponentModel.Win32Exception or InvalidOperationException) { failed++; }
            apps.SetItemChecked(i,false);
        }
        status.Text=$"Solicitações concluídas: {ok} · Falhas: {failed}.";
    }
}
