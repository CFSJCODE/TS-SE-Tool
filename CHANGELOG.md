# Histórico de mudanças

## Próxima versão

- Um `game.sii` vazio (0 bytes), deixado por uma gravação interrompida em versões antigas,
  agora é identificado como tal e a mensagem indica o backup disponível, em vez de sugerir
  um formato de save novo.
- Os blocos `player_vehicles`, `car_job_log` e `car_job_generator` do 1.62 são
  reconhecidos. Eles continuam gravados sem alteração, mas não geram mais aviso de bloco
  desconhecido.
- As mensagens de erro do aplicativo apontam para as issues deste fork, em vez do e-mail
  do autor original.

## 0.3.13.0 — Português (Brasil) e visual moderno

### Idioma
- Português (Brasil) passa a ser o idioma padrão. Configurações antigas com
  `Language=Default` abrem em pt-BR; o inglês continua disponível em **Idioma**.
- Arquivo `lang/pt-BR/lngfile.txt` completo: as 132 chaves que faltavam (gerenciador de
  perfis, editor de veículo, editor de motorista, editor de placa, garagens, motoristas,
  dicas de ferramenta e diálogos de versão do save) foram traduzidas e alguns termos
  foram revisados.
- Mensagens, títulos de diálogo, status e textos fixos do código e dos formulários foram
  traduzidos para pt-BR (carregar e gravar saves, Steam Cloud, perfis, comboio, cores,
  atualizações, tela de abertura).
- A pasta `lang` agora faz parte do repositório e é copiada para a saída da compilação.

### Visual
- Novo tema claro aplicado a todas as janelas (`UiTheme`): fonte Segoe UI no lugar de
  Microsoft Sans Serif, botões planos com realce ao passar o mouse, botões de ação em
  azul, menus e barra de status com cores neutras e grades de dados uniformes.
- Controles com cor própria (amostras de cor, habilidades, ADR) não são alterados.

## 0.3.12.0 (fork mantido)

Este fork continua o TS SE Tool a partir do `dev-branch` do autor original (0.3.11.0),
que é mais novo que o `master` original (0.3.1.0).

### Suporte aos jogos
- Saves até ETS2 / ATS 1.62 (versão de save 105) são aceitos.
- Versões de save não suportadas ou mais novas mostram um diálogo traduzível em vez de
  interromper o programa.
- A gravação do save mantém todos os atributos do save carregado, então atributos
  adicionados por versões mais novas do jogo não são mais perdidos (PR original #147).
- `SII_Decrypt.dll` atualizada (1.5.3.56) e decodificação segura com LF/CRLF
  (PR original #127).

### Segurança dos saves
- Os saves são gravados de forma atômica, e arquivos somente leitura geram uma mensagem
  clara sobre OneDrive / Steam Cloud (#62).
- Uma cópia de recuperação de `profile.sii`, `info.sii` e `game.sii` é feita antes de cada
  gravação em `backups\<jogo>\<perfil>\<save>\<data-hora>`; as 10 mais recentes são
  mantidas (#72).
- Reparar caminhão ou reboque mantém o número de rodas nos vetores de desgaste, e o
  tamanho dos vetores sempre bate com os elementos, então reboques e cargas não somem
  mais (#140).
- Contratar e demitir motoristas mantém em sincronia todos os vetores paralelos que o
  jogo espera (`driver_readiness_timer`, `driver_flags`, `driver_undrivable_truck_timers`,
  `driver_quit_warned`) (#75, #96).
- Corrigido o reset do grupo de motoristas que limpava o caminhão duas vezes e nunca o
  reboque.

### Perfis e pastas
- Os perfis são encontrados em Documentos, Documentos do OneDrive e em todas as contas
  Steam dentro de `userdata`, não só na primeira (#74, #99, #101, #131, #135).
- Perfis da Steam Cloud podem ser carregados após um aviso (#136).
- "Nenhum perfil encontrado" virou mensagem de status em vez de diálogo bloqueante
  (#110, #139).
- "Adicionar pasta personalizada" reconhece pastas de perfil e de save em mais formatos
  e nunca deixa todos os botões desativados (#79, #98).

### Estabilidade
- Os saves são trocados com `File.Replace`, então uma gravação com falha mantém o
  original.
- "Mudar caminhão atual" não trava mais com um frete ativo.
- Edições de acessórios feitas no editor de veículo são gravadas no save.
- Mover o motorista do jogador depois de rebaixar a sede não trava mais.
- Recontratar um motorista dispensado durante um frete não o duplica mais no save.
- Corrigidos travamentos em erros de carregamento, listas de motoristas vazias, garagens
  ausentes, acessórios e seleções do mercado de fretes (#104, #118, #121).
- O aviso de "blocos não identificados" virou entrada de log e mensagem de status
  (#144, #145).
- "Selecionar tudo / Desmarcar tudo" (Ctrl+A / Esc) nas listas de garagens e de cidades
  visitadas (PR original #103).

### Projeto
- A verificação e o download de atualizações usam as GitHub Releases deste fork. Uma
  release precisa conter `TS.SE.Tool.<versão>.zip` e `TS.SE.Tool.<versão>.zip.sha512`
  (o SHA-512 do zip em hexadecimal, por exemplo
  `(Get-FileHash -Algorithm SHA512 TS.SE.Tool.<versão>.zip).Hash`). Sem o checksum
  nenhuma atualização é oferecida.
- Compilação no GitHub Actions a cada push e pull request (#66).
