# Kaiz

## Atualizações pelo GitHub Pages

O fluxo em `.github/workflows/pages.yml` gera uma versão ClickOnce a cada envio para `main`.
No GitHub, em **Settings → Pages → Build and deployment**, selecione **GitHub Actions**.
Após a publicação, a instalação é disponibilizada em
https://silvaandriel123456-hue.github.io/kaiz-updates/Kaiz.application

Quem usa a versão portátil precisa instalar o ClickOnce uma vez. As versões ClickOnce
verificam atualizações ao iniciar e podem solicitar confirmação do Windows.
Os manifestos desta configuração são sem assinatura de editor, portanto o Windows pode
exibir um aviso de editor desconhecido. Para distribuição pública, configure um certificado
de assinatura de código válido antes de disponibilizar uma versão de produção.

Abra **Abrir Kaiz.cmd** ou **KaizAtual/Kaiz.exe**. A abertura animada dura cinco segundos.

O menu acompanha CPU, RAM e disco a cada dois segundos.
Para executar uma opção do menu principal, digite um número de 1 a 6 e pressione Enter.

## Jogos

A biblioteca contém 100 títulos numerados. Abra o jogo e selecione seu título.
Para Roblox, o processo é identificado pelo nome. Para os demais, vincule o executável do jogo.
O ajuste altera a prioridade do processo em execução para acima do normal quando permitido pelo Windows.
Use **Restaurar** ou feche o Kaiz para restaurar as prioridades alteradas.
O resultado depende do jogo e do computador. O Kaiz não altera arquivos do jogo.

## Memória e temporários

**Limpar memória** permite reduzir o conjunto de trabalho do Kaiz ou de aplicativos selecionados.
Aplicativos podem recarregar dados na RAM e ficar lentos temporariamente.
O Windows pode negar a operação em alguns processos.

**Temporários** analisa arquivos do usuário com mais de sete dias.
A exclusão é permanente e exige confirmação. Arquivos alterados, protegidos ou inacessíveis são ignorados.

Requisitos: Windows e .NET Desktop Runtime 10. O projeto pode ser recompilado com o SDK .NET 10 ou posterior usando `dotnet publish Otimizador.csproj -c Release -o Aplicativo`.
