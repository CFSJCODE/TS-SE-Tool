<div align="center">

# 🚛 TS SE Tool

### Editor de saves para Euro Truck Simulator 2 e American Truck Simulator

Edite dinheiro, nível, habilidades, garagens, caminhões, reboques, fretes e muito mais,
direto no seu save, com uma interface em português.

[![Build](https://img.shields.io/github/actions/workflow/status/CFSJCODE/TS-SE-Tool/build.yml?branch=master&style=for-the-badge&logo=githubactions&logoColor=white&label=build)](https://github.com/CFSJCODE/TS-SE-Tool/actions/workflows/build.yml)
[![Release](https://img.shields.io/github/v/release/CFSJCODE/TS-SE-Tool?style=for-the-badge&logo=github&label=vers%C3%A3o)](https://github.com/CFSJCODE/TS-SE-Tool/releases/latest)
[![Licença](https://img.shields.io/badge/licen%C3%A7a-Apache%202.0-D22128?style=for-the-badge&logo=apache&logoColor=white)](LICENSE)
[![Idioma](https://img.shields.io/badge/idioma-pt--BR-009C3B?style=for-the-badge)](TS%20SE%20Tool/lang/pt-BR/lngfile.txt)

![C#](https://img.shields.io/badge/C%23-7.3-239120?style=flat-square&logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/UI-Windows%20Forms-0078D4?style=flat-square&logo=windows&logoColor=white)
![Windows](https://img.shields.io/badge/Windows-x64-0078D6?style=flat-square&logo=windows11&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-2019%2B-5C2D91?style=flat-square&logo=visualstudio&logoColor=white)
![SQL Server Compact](https://img.shields.io/badge/SQL%20Server%20Compact-4.0-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)
![SharpZipLib](https://img.shields.io/badge/SharpZipLib-1.4.2-004880?style=flat-square&logo=nuget&logoColor=white)
![NuGet](https://img.shields.io/badge/NuGet-packages-004880?style=flat-square&logo=nuget&logoColor=white)
![GitHub Actions](https://img.shields.io/badge/CI-GitHub%20Actions-2088FF?style=flat-square&logo=githubactions&logoColor=white)

![ETS2](https://img.shields.io/badge/Euro%20Truck%20Simulator%202-at%C3%A9%201.62-1E88E5?style=flat-square)
![ATS](https://img.shields.io/badge/American%20Truck%20Simulator-at%C3%A9%201.62-E53935?style=flat-square)

[**Baixar**](https://github.com/CFSJCODE/TS-SE-Tool/releases/latest) ·
[Novidades](CHANGELOG.md) ·
[Como compilar](#-como-compilar) ·
[Projeto original](https://github.com/LIPtoH/TS-SE-Tool)

</div>

---

## ✨ Sobre

O **TS SE Tool** (Truck Simulator Save Editor Tool) é uma ferramenta para Windows que
lê, edita e grava os arquivos de save do **Euro Truck Simulator 2** e do
**American Truck Simulator**.

Este repositório é um **fork mantido** do [LIPtoH/TS-SE-Tool](https://github.com/LIPtoH/TS-SE-Tool),
com suporte às versões recentes dos jogos, correções de segurança dos saves, interface
totalmente traduzida para **português (Brasil)** e um visual moderno.

> [!WARNING]
> Sempre feche o jogo antes de salvar e prefira **saves manuais** a salvamentos
> automáticos. O programa cria uma cópia de recuperação antes de cada gravação, mas um
> backup próprio nunca é demais.

## 🧰 O que dá para fazer

| Área | Recursos |
| --- | --- |
| 👤 **Perfil** | Nível e experiência do jogador, habilidades (ADR, longa distância, carga de alto valor, carga frágil, entrega pontual, ecocondução), cores do usuário |
| 🗂️ **Perfis e saves** | Saves locais, da Steam e de pastas personalizadas; renomear, clonar e restaurar backups de perfis; importar e exportar configurações |
| 🏢 **Empresa** | Dinheiro da conta, cidade sede, cidades visitadas, compra e melhoria de garagens, contratação e demissão de motoristas |
| 🚚 **Caminhão** | Reparo e abastecimento, troca do caminhão atual, editor de veículo e de placa, compartilhamento de pintura e configurações |
| 🛻 **Reboque** | Reparo, troca do reboque atual, placa e detalhes |
| 📦 **Mercado de fretes** | Criação de fretes personalizados com origem, destino, carga, reboque e urgência |
| 🏭 **Mercado de cargas** | Edição básica e sorteio das cargas por cidade e empresa |
| 🧭 **Ferramentas de comboio** | Compartilhar posição do caminhão, caminhos do GPS e pacotes de posições para comboio |

## 🖥️ Requisitos

- **Windows 10 ou 11** (x64)
- **[.NET Framework 4.7.2](https://dotnet.microsoft.com/download/dotnet-framework/net472)** ou mais recente
- Euro Truck Simulator 2 e/ou American Truck Simulator (saves até a versão **1.62**)

## 🚀 Como usar

1. Baixe o arquivo `TS.SE.Tool.<versão>.zip` na [página de releases](https://github.com/CFSJCODE/TS-SE-Tool/releases/latest).
2. Extraia tudo em uma pasta (mantenha as pastas `img` e `lang` junto do `.exe`).
3. Abra o jogo uma vez, faça um **save manual** e feche o jogo.
4. Abra o `TS SE Tool.exe`, escolha o jogo (**ETS 2** ou **ATS**), o perfil e o save.
5. Clique em **Carregar**, faça as alterações e clique em **Salvar**.

> [!TIP]
> Se o perfil estiver na **Steam Cloud**, a Steam pode trocar o save editado pela cópia da
> nuvem. No jogo, vá em **Editar perfil** e desative **Usar Steam Cloud** antes de editar.

O idioma pode ser trocado a qualquer momento no menu **Idioma**. O padrão deste fork é
português (Brasil); inglês, espanhol, alemão, francês, italiano, russo e outros idiomas
continuam disponíveis.

## 🛠️ Como compilar

```powershell
git clone https://github.com/CFSJCODE/TS-SE-Tool.git
cd TS-SE-Tool
nuget restore "TS SE Tool.sln"
msbuild "TS SE Tool.sln" /p:Configuration=Release
```

Também dá para abrir a solução `TS SE Tool.sln` no **Visual Studio 2019 ou mais recente**
(carga de trabalho *Desenvolvimento para desktop com .NET*). O GitHub Actions compila o
projeto a cada push e pull request.

## 📁 Estrutura do repositório

```
TS SE Tool/
├── CustomClasses/        # Leitura e gravação dos blocos do save, utilidades e tema visual
├── Forms/                # Janelas e abas da interface (Windows Forms)
├── lang/                 # Arquivos de idioma (pt-BR é o padrão)
├── RMcode/               # Gerenciador de recursos baseado em arquivos de texto
├── FormMain*.cs          # Janela principal
└── TS SE Tool.csproj
TS SET Updater/           # Atualizador que baixa as releases deste fork
```

## 🌍 Traduções

As traduções ficam em `TS SE Tool/lang/<idioma>/lngfile.txt`, no formato `chave;texto`.
O arquivo `lang/Default/lngfile.txt` define todas as chaves; cada idioma substitui só as
que traduz. Correções na tradução pt-BR são bem-vindas por pull request.

## 🤝 Créditos

- **LIPtoH**, autor original do TS SE Tool.
- Tradutores da comunidade listados no pacote de idiomas (pt-BR original por **3L0N**).
- **CFSJCODE**, manutenção deste fork, tradução completa para pt-BR e novo visual.

## 📄 Licença

Distribuído sob a [Licença Apache 2.0](LICENSE). Euro Truck Simulator 2 e American Truck
Simulator são marcas da SCS Software; este projeto não tem relação oficial com a SCS.
