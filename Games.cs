using System.Diagnostics;
using System.Drawing;
using System.Text.Json;
using System.Windows.Forms;

namespace Kaiz;

sealed class GamePriorities
{
    readonly Dictionary<int,(Process Process,ProcessPriorityClass Original)> active=new();
    public void Optimize(string processName,string? path)
    {
        var matches=Process.GetProcessesByName(processName);
        int changed=0,failed=0;
        foreach(var p in matches)
        {
            bool retained=false;
            try
            {
                if(path!=null && !string.Equals(p.MainModule?.FileName,path,StringComparison.OrdinalIgnoreCase)) continue;
                if(active.ContainsKey(p.Id)) continue;
                var original=p.PriorityClass;
                if(original!=ProcessPriorityClass.Normal && original!=ProcessPriorityClass.BelowNormal) continue;
                p.PriorityClass=ProcessPriorityClass.AboveNormal;
                active.Add(p.Id,(p,original)); retained=true; changed++;
            }
            catch(Exception e) when(e is System.ComponentModel.Win32Exception or InvalidOperationException or System.ComponentModel.InvalidEnumArgumentException)
            { failed++; }
            finally { if(!retained) p.Dispose(); }
        }
        MessageBox.Show($"Processos ajustados: {changed}. Falhas de acesso: {failed}.\n"+
            (matches.Length==0?"Abra o jogo primeiro e tente novamente.":"A prioridade original será restaurada ao fechar o Kaiz."),
            "Otimização de jogos",MessageBoxButtons.OK,MessageBoxIcon.Information);
    }
    public void Check()
    {
        foreach(var key in active.Keys.ToArray())
        {
            try { if(!active[key].Process.HasExited) continue; } catch(InvalidOperationException) {}
            active[key].Process.Dispose(); active.Remove(key);
        }
    }
    public void Restore()
    {
        foreach(var entry in active.Values)
        {
            try
            {
                if(!entry.Process.HasExited && entry.Process.PriorityClass==ProcessPriorityClass.AboveNormal)
                    entry.Process.PriorityClass=entry.Original;
            }
            catch(Exception e) when(e is System.ComponentModel.Win32Exception or InvalidOperationException) {}
            finally { entry.Process.Dispose(); }
        }
        active.Clear();
    }
}

sealed class GamesWindow : Form
{
    static readonly string[] Names={
        "Roblox",
        "Minecraft",
        "Fortnite",
        "Valorant",
        "Counter-Strike 2",
        "Grand Theft Auto V",
        "League of Legends",
        "Dota 2",
        "Apex Legends",
        "Rocket League",
        "Call of Duty: Warzone",
        "Overwatch 2",
        "Rainbow Six Siege",
        "PUBG: Battlegrounds",
        "Genshin Impact",
        "Honkai: Star Rail",
        "Zenless Zone Zero",
        "Elden Ring",
        "Dark Souls III",
        "Sekiro: Shadows Die Twice",
        "Baldur's Gate 3",
        "The Witcher 3",
        "Cyberpunk 2077",
        "Red Dead Redemption 2",
        "Hogwarts Legacy",
        "Palworld",
        "Helldivers 2",
        "Warframe",
        "Destiny 2",
        "Path of Exile",
        "Diablo IV",
        "World of Warcraft",
        "Final Fantasy XIV",
        "The Elder Scrolls V: Skyrim",
        "Fallout 4",
        "Starfield",
        "Terraria",
        "Stardew Valley",
        "Don't Starve Together",
        "Hades",
        "Hades II",
        "Hollow Knight",
        "Celeste",
        "Cuphead",
        "Dead Cells",
        "Risk of Rain 2",
        "Among Us",
        "Fall Guys",
        "Brawlhalla",
        "Team Fortress 2",
        "Left 4 Dead 2",
        "Portal 2",
        "Half-Life 2",
        "Garry's Mod",
        "Phasmophobia",
        "Lethal Company",
        "Content Warning",
        "Dead by Daylight",
        "Resident Evil 4",
        "Resident Evil Village",
        "The Last of Us Part I",
        "God of War",
        "God of War Ragnarök",
        "Marvel's Spider-Man Remastered",
        "Marvel's Spider-Man: Miles Morales",
        "Horizon Zero Dawn",
        "Horizon Forbidden West",
        "Ghost of Tsushima",
        "Forza Horizon 5",
        "Forza Horizon 4",
        "Assetto Corsa",
        "BeamNG.drive",
        "Euro Truck Simulator 2",
        "American Truck Simulator",
        "Farming Simulator 22",
        "Cities: Skylines",
        "Cities: Skylines II",
        "Civilization VI",
        "Age of Empires II: Definitive Edition",
        "Age of Empires IV",
        "StarCraft II",
        "War Thunder",
        "World of Tanks",
        "Enlisted",
        "Titanfall 2",
        "Battlefield 1",
        "Battlefield V",
        "Battlefield 2042",
        "DOOM Eternal",
        "Borderlands 3",
        "Sea of Thieves",
        "No Man's Sky",
        "Subnautica",
        "Raft",
        "Grounded",
        "Satisfactory",
        "Factorio",
        "RimWorld",
        "Project Zomboid",
        "Unturned"
    };
    readonly GamePriorities priorities;
    readonly ListBox list=new();
    readonly TextBox search=new();
    readonly Label info=new(), binding=new();
    readonly Dictionary<string,string> paths=new();
    readonly string config=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Kaiz","games.json");
    readonly List<int> visible=new();
    public GamesWindow(GamePriorities priorities)
    {
        this.priorities=priorities;
        Text="Kaiz | Otimizar jogos"; ClientSize=new Size(850,610); BackColor=Terminal.Bg; ForeColor=Terminal.Text;
        Font=Terminal.Mono(11); FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false;
        StartPosition=FormStartPosition.CenterParent;
        try { if(File.Exists(config)) paths=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(config))??new(); }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or JsonException) {}
        Terminal.Label(this,"[ BIBLIOTECA DE JOGOS ]",24,18,800,32,15,Terminal.Pink);
        Terminal.Label(this,"100 títulos · abra o jogo e ajuste sua prioridade.",24,54,800,26,10,Terminal.Dim);
        Terminal.Label(this,"Buscar >",24,93,95,26,11,Terminal.Cyan);
        search.Location=new Point(118,90); search.Size=new Size(708,30); search.BackColor=Terminal.Panel; search.ForeColor=Terminal.Text;
        Controls.Add(search);
        list.Location=new Point(24,130); list.Size=new Size(802,310); list.BackColor=Terminal.Panel; list.ForeColor=Terminal.Text;
        Controls.Add(list);
        binding.Location=new Point(24,452); binding.Size=new Size(800,30); binding.ForeColor=Terminal.Dim; Controls.Add(binding);
        Terminal.Button(this,"[ 1 ] Vincular .exe",24,490,240,40,(_,_)=>Bind());
        Terminal.Button(this,"[ 2 ] Otimizar jogo",278,490,270,40,(_,_)=>Optimize());
        Terminal.Button(this,"[ 3 ] Restaurar",562,490,264,40,(_,_)=>{ priorities.Restore(); info.Text="Prioridades restauradas."; });
        info.Location=new Point(24,546); info.Size=new Size(802,45); info.ForeColor=Terminal.Cyan;
        info.Text="Selecione um título. Roblox é reconhecido automaticamente."; Controls.Add(info);
        search.TextChanged+=(_,_)=>Filter();
        list.SelectedIndexChanged+=(_,_)=>ShowBinding();
        Filter();
    }
    int Selected => list.SelectedIndex>=0 && list.SelectedIndex<visible.Count?visible[list.SelectedIndex]:-1;
    void Filter()
    {
        list.BeginUpdate(); list.Items.Clear(); visible.Clear();
        for(int i=0;i<Names.Length;i++)
        {
            if(!Names[i].Contains(search.Text.Trim(),StringComparison.OrdinalIgnoreCase)) continue;
            visible.Add(i); list.Items.Add($"[ {i+1:000} ]  {Names[i]}");
        }
        list.EndUpdate(); if(list.Items.Count>0) list.SelectedIndex=0;
    }
    void ShowBinding()
    {
        int i=Selected; if(i<0) { binding.Text="Nenhum título selecionado."; return; }
        string name=Names[i];
        binding.Text=paths.TryGetValue(name,out var path)?"Executável: "+path:
            name=="Roblox"?"Executável: RobloxPlayerBeta (automático)":"Executável: vincule o arquivo do jogo.";
    }
    void Bind()
    {
        int i=Selected; if(i<0) return;
        using var dialog=new OpenFileDialog { Filter="Executáveis (*.exe)|*.exe",Title="Selecione o executável do jogo",CheckFileExists=true };
        if(dialog.ShowDialog(this)!=DialogResult.OK) return;
        paths[Names[i]]=dialog.FileName;
        try { Directory.CreateDirectory(Path.GetDirectoryName(config)!); File.WriteAllText(config,JsonSerializer.Serialize(paths)); }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException) { info.Text="Vínculo disponível apenas nesta sessão."; }
        ShowBinding();
    }
    void Optimize()
    {
        int i=Selected; if(i<0) return;
        string name=Names[i];
        if(paths.TryGetValue(name,out var path))
        {
            if(!File.Exists(path)) { info.Text="O executável vinculado não existe. Vincule novamente."; return; }
            priorities.Optimize(Path.GetFileNameWithoutExtension(path),path);
        }
        else if(name=="Roblox") priorities.Optimize("RobloxPlayerBeta",null);
        else info.Text="Vincule o executável do jogo antes de otimizar.";
    }
}
