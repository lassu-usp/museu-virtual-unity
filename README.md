# Museu Virtual de Tecnologia · Projeto Unity

Projeto Unity (URP) do **Museu Virtual de Tecnologia do LASSU-USP**: o espaço 3D em que o visitante navega e interage com as peças do acervo, no desktop e no navegador (WebGL).

Os objetos do acervo, escaneados a laser, são modelados no repositório irmão [`museu-virtual-3d`](https://github.com/lassu-usp/museu-virtual-3d) (privado), da nuvem de pontos até modelos otimizados para tempo real. Este repositório recebe esses modelos e cuida do resto: o espaço do museu, a montagem dos objetos no Unity, as dinâmicas de interação e os builds.

## Sobre o projeto

| | |
|---|---|
| **Laboratório** | LASSU · Laboratório de Sustentabilidade, Escola Politécnica da USP |
| **Projeto temático** | SFI2 · Fatiamento de Infraestruturas de Internet do Futuro (FAPESP 2018/23097-3) |
| **Frente de trabalho** | Realidade Virtual |
| **Coordenação** | Profa. Dra. Tereza Cristina Melo de Brito Carvalho |
| **Plataformas-alvo** | Desktop (primeira versão) e WebGL/navegador (versão otimizada) |
| **Motor** | Unity 6000.5.7f1 · Universal Render Pipeline (URP) 17.5 |

## Como os dois repositórios se dividem

```text
escaneamento a laser
        │  nuvem de pontos
        ▼
museu-virtual-3d       etapas 0–5: nuvem limpa, malha detalhada, low-poly,
                       texturas, LODs, colisores e exportação
        │  objetos/<codigo>_<nome>/05_export/desktop/ e webgl/
        ▼
museu-virtual-unity    etapa 6 em diante: materiais URP, LODGroup, física, prefab,
                       interação, espaço do museu e builds
```

| No `museu-virtual-3d` | Aqui |
|---|---|
| Nuvens de pontos, malhas detalhadas e arquivos `.blend` | Cópia dos pacotes de exportação (FBX, texturas e manifesto) |
| Geometria, UVs, texturas, LODs e malhas de colisão | Materiais URP, `LODGroup`, colisores, `Rigidbody` e prefabs `PF_*` |
| Scripts Python de processamento e a ficha de cada objeto | Espaço do museu, navegação, interação e builds |

**Fonte única:** geometria e texturas dos objetos do acervo só são editadas no `museu-virtual-3d`. Se algo estiver errado no Unity (escala, pivô, UV, normal, textura), corrija lá, reexporte a etapa 5 e atualize os arquivos aqui.

## Objetos do acervo

| Código | Objeto | Prefab | Integração no Unity |
|---|---|---|---|
| `ATR` | Atari | `PF_ATR_Atari2600` | em revisão: materiais, LODs, colisões e interação integrados |
| `MFX` | MicroFlex-4 | `PF_MFX_Microflex4` | em revisão: gabinete fixo, teclado pegável e variantes desktop/WebGL integrados |
| `MOT` | Motorola | — | não iniciada |
| `ORE` | Orelhão | — | não iniciada |
| `PTF` | Patinho Feio | `PF_PTF_PatinhoFeio` | em revisão: painel operável no desktop e no WebGL, com entrada pelas chaves, execução e leitura dos registradores |
| `TJG` | Telejogo | `PF_TJG_Telejogo` | em revisão: console pegável e variantes desktop/WebGL integrados; pacote ainda sem revisão no `museu-virtual-3d` |

Status possíveis: `não iniciada` · `em andamento` · `em revisão` · `concluída`. O andamento da modelagem (etapas 0 a 5) e os responsáveis ficam na tabela de objetos do `museu-virtual-3d`.

## Espaço do museu

O espaço é a **Galeria das Órbitas**: um hall de entrada e sete salas cronológicas, de 1940 a 2000, ligadas por portões cinéticos, em um percurso de cerca de 157 m. Ele fica em `Assets/Museu/` e já está na cena principal, `Assets/Scenes/Museu.unity`:

- `Art/`: malhas geradas no editor, texturas de acabamento, reflexos pré-calculados, numerais dos portões e ícones de teclado e mouse do pacote [Mr. Breakfast’s Free Prompts (CC0)](https://mrbreakfastsdelight.itch.io/mr-breakfasts-free-prompts);
- `Data/MuseumTourCatalog.asset`: ordem das décadas, textos curatoriais e pontos de exposição;
- `Materials/`: materiais URP Lit do espaço, por função e por década;
- `Prefabs/`: hall, módulo de sala, expositores (pedestal, vitrine e painel) e o visitante;
- `Scripts/`: portões, salas, HUD e as ferramentas do menu **Museum LASSU**.

Dos 28 pontos de exposição, 3 recebem peças do acervo; os outros 25 continuam como placeholders. O Patinho Feio, grande demais para um pedestal, fica no piso da sala de 1970, entre dois expositores. Portões, oclusão, acabamentos e a regeneração da cena estão documentados em [`Assets/Museu/README.md`](Assets/Museu/README.md).

## Estrutura

```text
.
├── Assets/
│   ├── Museu/                        espaço do museu (Galeria das Órbitas)
│   │   ├── Art/                      malhas geradas, texturas, reflexos e tipografia
│   │   ├── Data/                     catálogo do percurso
│   │   ├── Materials/                materiais URP Lit do espaço
│   │   ├── Prefabs/                  hall, salas, expositores e visitante
│   │   └── Scripts/                  portões, salas, HUD e ferramentas do espaço
│   ├── Objetos/                      objetos do acervo (criada com o primeiro objeto)
│   │   └── <codigo>_<nome>/          ex.: ATR_atari/, o mesmo nome da pasta no museu-virtual-3d
│   │       ├── desktop/              cópia de 05_export/desktop/: FBX, texturas/ e manifesto.json
│   │       ├── webgl/                cópia de 05_export/webgl/
│   │       ├── Materiais/            materiais URP Lit (MAT_<CODIGO>_<Componente>)
│   │       └── PF_<CODIGO>_<Nome>.prefab
│   ├── Scenes/                       cenas; Museu.unity é a principal e Museu/ guarda o bake de oclusão
│   ├── Scripts/                      código C# de navegação e interação (criada com o primeiro script)
│   ├── Settings/                     assets do URP: PC_* (desktop) e Mobile_* (WebGL)
│   └── InputSystem_Actions.inputactions   ações de entrada (Input System)
├── Packages/                         pacotes do projeto (manifest.json e packages-lock.json)
├── ProjectSettings/                  configurações do projeto
├── Tools/                            gerador offline dos numerais dos portões
├── .gitattributes                    regras do Git LFS e do merge de cenas e prefabs
└── .gitignore                        Library/, Temp/, Logs/, UserSettings/, builds e arquivos gerados
```

As pastas `desktop/` e `webgl/` de cada objeto mantêm o nome que têm no `museu-virtual-3d`.

## Convenções

Herdadas do `museu-virtual-3d`, valem para tudo o que vem de lá:

- **Unidade:** metros. **Eixo vertical:** Y no Unity (o exportador já converte do Z do Blender).
- **Pivô:** no centro da base de cada peça, com a base em altura 0.
- **Nomes:** `<CODIGO>_<Componente>_<sufixo>`, sem acentos nem espaços. Ex.: `ATR_Joystick_LOD0`. O prefab do objeto é `PF_<CODIGO>_<Nome>` e os materiais, `MAT_<CODIGO>_<Componente>`, como no `manifesto.json`.
- **Níveis de detalhe:** `LOD0` (mais detalhado), `LOD1`, `LOD2`. Malhas de colisão com sufixo `_COL`.
- **Texturas no URP Lit:** `BaseColor` (sRGB), `Normal` (padrão OpenGL, Y+, o mesmo do Unity), `MetallicSmoothness` (metal no R, suavidade no A) e `Occlusion`. O `ORM` serve às fontes e ao `.glb`; não vai para o URP.
- **Interação de cada peça:** `estatica`, `pegavel` ou `removivel`, no campo `interacao` do `manifesto.json`.
- **Orçamento (LOD0):** no desktop, até ~30 mil triângulos por peça e texturas 2K; no WebGL, ~10–15 mil e texturas 1K comprimidas.

Deste repositório:

- **Nomes no espaço do museu:** os materiais seguem a função e a década (`Orbit_Bronze`, `Era_1970_Wall`, `Gate_Walnut`). As ferramentas do menu **Museum LASSU** os encontram pelo nome; não os renomeie.
- **Arquivos `.meta`:** cada asset tem um `.meta` com o GUID que as cenas e os prefabs usam para encontrá-lo. Commite o `.meta` junto com o asset e mova ou renomeie assets **dentro do Unity**, não pelo Explorer. O projeto usa `Visible Meta Files` e serialização `Force Text`; mantenha essas opções.
- **Entrada:** o projeto está configurado para o Input System (*Active Input Handling: Input System Package (New)*). As ações do visitante ficam em `Assets/InputSystem_Actions.inputactions`, cujo mapa `Player` traz `Move`, `Look`, `Sprint`, `Interact` e `Focus`.
- **Codificação:** salve C#, JSON e Markdown em UTF-8, para os acentos não se corromperem entre editores.

## Como começar

1. Instale o [Unity Hub](https://unity.com/download) e, por ele, o editor **6000.5.7f1**, a versão gravada em `ProjectSettings/ProjectVersion.txt`, com o módulo de build para Web (WebGL). Abra o projeto sempre nessa versão: trocar de versão altera arquivos do projeto inteiro e precisa ser combinado com a equipe.
2. Instale o [Git](https://git-scm.com/) e o [Git LFS](https://git-lfs.com/) e rode uma vez na sua máquina:
   ```bash
   git lfs install
   ```
   Sem o LFS, FBX, imagens e fontes chegam como "ponteiros" de texto, e o Unity não consegue importá-los.
3. Clone o repositório:
   ```bash
   git clone https://github.com/lassu-usp/museu-virtual-unity.git
   ```
4. No Unity Hub, use **Add › Add project from disk** e escolha a pasta clonada. A primeira abertura gera a pasta `Library/` e leva alguns minutos.
5. Abra a cena `Assets/Scenes/Museu.unity`.
6. **Recomendado:** configure o Smart Merge do Unity, que mescla cenas e prefabs entendendo a estrutura deles. O `.gitattributes` já associa esses arquivos ao driver `unityyamlmerge`; falta registrá-lo no seu Git. No Git Bash, dentro do repositório:
   ```bash
   git config merge.unityyamlmerge.name "Unity SmartMerge"
   git config merge.unityyamlmerge.driver '"C:/Program Files/Unity/Hub/Editor/6000.5.7f1/Editor/Data/Tools/UnityYAMLMerge.exe" merge -h -p --force --fallback none %O %B %A %A'
   git config merge.unityyamlmerge.recursive binary
   ```
   Ajuste o caminho se o editor estiver instalado em outro lugar. Quando a mesma propriedade muda nos dois lados, o Git ainda acusa conflito: o terminal lista as propriedades em disputa, e o arquivo fica com o valor da outra branch, sem marcadores `<<<<<<<`. Ajuste no Unity e conclua o merge normalmente.

### Ferramentas

| Ferramenta | Uso |
|---|---|
| Unity 6000.5.7f1 (URP) | projeto, cenas e builds |
| Visual Studio, Rider ou VS Code | código C#; as configurações desses editores ficam fora do Git |
| Git e Git LFS | versionamento; FBX, imagens e fontes vão pelo LFS |

## Integrar um objeto do acervo

É a etapa 6 do fluxo do `museu-virtual-3d` (*Validação no Unity*). Lá, o guia do pacote de cada objeto (ex.: `objetos/ATR_atari/05_export/README.md`) traz os detalhes e os cuidados específicos. O roteiro geral:

1. **Pegue o pacote na `main` do `museu-virtual-3d`** e anote o commit (`git log -1 --format=%h`); ele vai na mensagem de commit daqui.
2. **Copie** `objetos/<codigo>_<nome>/05_export/desktop/` para `Assets/Objetos/<codigo>_<nome>/desktop/`: os FBX (níveis de detalhe e `_COL`), a pasta `texturas/` e o `manifesto.json`. Faça o mesmo com `webgl/` quando o build WebGL precisar dele. **Não copie** os `.glb` (o Unity não importa glTF sem um pacote extra) nem o `.blend` (o Unity tentaria convertê-lo abrindo o Blender da máquina).
3. **Configure a importação** no Inspector:
   - FBX, aba *Model*: `Normals` e `Tangents` em `Import`, para preservar as normais e tangentes exportadas. Confira a escala: as peças vêm em metros, com as medidas do `manifesto.json` (o console do Atari, por exemplo, tem ~34 cm de comprimento).
   - FBX, aba *Rig*: `Animation Type: None`, porque as peças não têm animação.
   - Texturas: `BaseColor` com `sRGB (Color Texture)` ligado; `Normal` com `Texture Type: Normal map`; `MetallicSmoothness` e `Occlusion` com `sRGB` desligado.
4. **Crie os materiais URP Lit** listados em `materiais` no `manifesto.json` (ex.: `MAT_ATR_Console`), na pasta `Materiais/` do objeto:

   | Mapa | No material URP Lit |
   |---|---|
   | `BaseColor` | Base Map, com cor branca |
   | `Normal` | Normal Map, intensidade 1 |
   | `MetallicSmoothness` | Metallic Map, com `Smoothness` em 1 e `Source: Metallic Alpha` |
   | `Occlusion` | Occlusion Map, intensidade 1 |

   Depois, na aba *Materials* de cada FBX, remapeie os materiais importados para esses `MAT_*`. Com os nomes iguais aos do FBX, o botão *Search and Remap* faz isso de uma vez.
5. **Monte o prefab** `PF_<CODIGO>_<Nome>` (ex.: `PF_ATR_Atari2600`), mantendo a hierarquia do pacote, com uma raiz `<CODIGO>_<Componente>_Root` por peça:
   - **Níveis de detalhe:** em cada raiz, junte as malhas `LOD0`…`LODn` num `LODGroup` próprio, para a peça poder ser manipulada sozinha. Comece pelas transições do manifesto (`lod_transicoes_altura_relativa_tela`) e calibre com a câmera real.
   - **Colisores:** siga `colisores.<peça>.tipo` do manifesto: `BoxCollider` do tamanho da caixa `_COL` ou `MeshCollider` com `Convex` ligado, usando a malha `_COL`. As malhas `_COL` não aparecem na cena: remova ou desative os renderers delas.
   - **Física:** peças `estatica` têm só o colisor; `pegavel` e `removivel` ganham um `Rigidbody`, começando cinemático. Confira o guia do pacote: no Atari, por exemplo, a caixa do console cobre o encaixe do cartucho, e a colisão entre os dois precisa ser ignorada enquanto ele estiver encaixado.
6. **Valide** numa cena de teste: escala, pivôs, normal maps, trocas de LOD, colisores (com *Gizmos*) e triângulos (janela *Stats*). Problemas de geometria ou textura voltam para o `museu-virtual-3d` (veja *Fonte única*, acima).
7. **Instale na galeria:** em `MuseumCollectionPlacement`, indique a peça, a década e o ponto de exposição, e rode **Museu › Acervo › Instalar peças na galeria**. O comando associa o prefab ao `Model Prefab` do expositor, atualiza o catálogo, vira a peça para o visitante, desce a placa de legenda e acrescenta a luz da exposição. Use um pedestal: a caixa de vidro da vitrine bloqueia a seleção da peça, e o painel de parede não comporta objetos. Uma peça grande demais para o pedestal vai no piso, em `FloorPlacements`: o mesmo comando a coloca entre dois expositores da mesma parede, virada para o caminho e com luz própria, fora das faixas de caminhada e dos acessos aos expositores.
8. **Registre:** atualize a [tabela de objetos](#objetos-do-acervo) e a etapa 6 na ficha do objeto, no `museu-virtual-3d`. No commit, cite a origem. Ex.: `ATR: importa o pacote desktop da etapa 5 (museu-virtual-3d 07811b8)`.

**Para atualizar um objeto já integrado,** sobrescreva os arquivos no lugar, **sem apagar os `.meta`**. Assim os GUIDs, as configurações de importação e as referências dos prefabs continuam valendo; apagar e recriar a pasta quebra o prefab.

## Interação

| Dinâmica | Descrição | Status |
|---|---|---|
| Navegação em primeira pessoa | andar, olhar em volta e correr, com teclado, mouse ou gamepad | implementada |
| Portão cinético | as ripas se abrem com E, nos dois sentidos, e se fecham quando o visitante se afasta, mesmo sem atravessar | implementada nos sete arcos da galeria |
| Faixa da sala | ao entrar em uma sala, número, título e texto curatorial são escritos progressivamente no HUD | implementada nas sete salas |
| Peça estática | permanece na exposição e apresenta sua descrição | implementada no console do Atari e no gabinete do MicroFlex-4 |
| Peça pegável | o visitante pega, gira, aproxima e devolve a peça | implementada no joystick, nos paddles, no teclado do MicroFlex-4 e no console do Telejogo |
| Peça removível | a peça sai do encaixe e retorna à pose original | implementada no cartucho |

A dinâmica de cada peça vem do `manifesto.json` e da ficha do objeto. O código fica em `Assets/Scripts/` e usa as ações de `InputSystem_Actions.inputactions` (veja [Convenções](#convenções)).

Abra `Assets/Scenes/Museu.unity`, entre no Play Mode e clique em **Entrar / continuar a visita**. O visitante começa no hall e segue o fio de bronze pelas salas. Na sala de 1970, o Telejogo está no pedestal à esquerda e o Atari, no pedestal à direita; logo depois do Telejogo, o Patinho Feio fica no piso. Mire no computador e pressione **E** para operar o painel. No tutorial, você executa o contador residente, grava a soma e o salto de um programa de Fibonacci e escolhe nas chaves qual termo calcular. Você pode pulá-lo, repeti-lo com **T** ou consultar o manual com **M**. O MicroFlex-4 está no pedestal à esquerda da sala de 1980. Até a primeira peça, são quatro portões.

| Controle | Ação |
|---|---|
| WASD ou setas | caminhar |
| Mouse | olhar em volta |
| Shift | correr |
| Z | alternar o zoom de 2×. No painel do Patinho Feio, mova o mouse para explorar os controles e clique para operá-los. Pressione Z novamente para ver o painel inteiro |
| E | examinar a peça sob a mira, a até 2 metros; devolver/fechar a inspeção; sem peça sob a mira, abrir o portão à frente, a até 3,2 metros |
| Arrastar com o botão esquerdo | girar uma peça durante a inspeção |
| Roda do mouse / R | aproximar ou afastar / restaurar a orientação da inspeção |
| Esc | devolver a peça ou liberar o cursor e pausar |
| Clique fora dos botões, na pausa | retomar a visita e recapturar o cursor |

A inspeção interrompe a caminhada. As peças manipuláveis ficam cinemáticas e sem colisão enquanto estão nas mãos; ao devolver, recuperam exatamente a pose e os colisores da exposição. Não há arremesso ou queda livre. Paredes, móveis e portões fechados bloqueiam tanto a passagem quanto a seleção de objetos atrás deles. A pausa oferece botões para continuar e voltar ao ponto inicial; no desktop, também permite sair do museu e encerrar o aplicativo. Os controles ficam no HUD inferior, com as teclas contornadas.

Um portão aberto permanece aberto enquanto o visitante está a até 5 metros da passagem. Ao sair dessa região, em qualquer direção, o fechamento começa após 0,65 segundo, mesmo sem travessia. Voltar à região durante o fechamento reabre o portão; aproximar-se de um portão já fechado continua exigindo E.

Um toque em E nunca aciona peça e portão ao mesmo tempo: a peça sob a mira tem prioridade, e devolvê-la não abre um portão próximo. Com o cursor liberado ou durante uma inspeção, os portões ficam suspensos.

O foco aproxima suavemente a visão, reduzindo o campo de visão de 68° para 34°, com sensibilidade do olhar proporcional. Z devolve a visão normal no mesmo ritmo, com o tamanho da imagem fazendo o caminho inverso da entrada. Andar, correr, interagir, girar uma peça, usar a roda, executar outro comando, pausar ou perder o foco da janela também encerram o modo imediatamente, com a mesma saída suave. Movimento mantido ou simultâneo ao Z tem prioridade. A ação está disponível durante a visita e a inspeção, e fica desativada na pausa.

`Assets/Scenes/ATR_Validacao.unity` apresenta o conjunto com luz neutra. O menu **Museu › Atari › Validar integração** confere os dois prefabs, incluindo escala, materiais, triângulos, LODs e colisores. Os outros comandos desse menu reconstroem materiais/prefabs e cenas; salve suas alterações antes de usá-los.

`Assets/Scenes/MFX_Validacao.unity` apresenta o MicroFlex-4 com luz neutra. O menu **Museu › MicroFlex** importa o pacote do repositório irmão, monta os prefabs, instala a peça na galeria e valida os assets. Gabinete e alça permanecem fixos; o teclado pode ser retirado, girado, aproximado e devolvido. A [ficha de integração](Assets/Objetos/MFX_microflex4/README.md) registra a origem e a validação.

`Assets/Scenes/TJG_Validacao.unity` apresenta o Telejogo com luz neutra. O menu **Museu › Telejogo** monta os prefabs a partir das cópias deste repositório, instala a peça na galeria e valida os assets. O console pode ser retirado, girado, aproximado e devolvido. A [ficha de integração](Assets/Objetos/TJG_telejogo/README.md) registra a origem e a validação.

`Assets/Scenes/PTF_Validacao.unity` apresenta o Patinho Feio com luz neutra. O menu **Museu › Patinho Feio** importa o pacote do repositório irmão, monta os prefabs, instala a peça no piso da galeria e valida os assets. Suporte e computador ficam fixos. O visitante clica nos controles do modelo e acompanha o resultado nas lentes do painel. A [ficha de integração](Assets/Objetos/PTF_patinhofeio/README.md) registra a origem e a validação.

O menu **Museu › Acervo › Validar galeria (cena)** reúne as validações do espaço (percurso, portões, décadas e oclusão) e confere o acervo instalado. Em uma instância batch dedicada, `-executeMethod MuseuVirtual.Editor.MuseumFocusValidation.RunBatch` também percorre a galeria no Play Mode com entradas simuladas: atravessa os sete portões, inspeciona cada peça e testa foco, pausa e o compartilhamento da tecla E. O relatório e as capturas ficam em `Logs/Galeria/`.

## Desktop e WebGL

- A primeira versão é para desktop. A de navegador (WebGL) é otimizada e usa os pacotes `webgl/` dos objetos: menos triângulos, menos níveis de detalhe e texturas menores.
- O processador de build troca o `Model Prefab` dos expositores de Atari, MicroFlex e Telejogo, e a instância do Patinho Feio no piso, pelos respectivos prefabs `_WebGL` somente na cópia da cena usada no build WebGL. A cena de edição continua usando as variantes desktop.
- A oclusão entre as salas usa o Occlusion Culling nativo do Unity, com o bake salvo em `Assets/Scenes/Museu/`. O GPU Resident Drawer fica desligado em `PC_RPAsset`, como na medição de referência do espaço.
- Atari: **6.546 / 3.590 / 1.816** triângulos visuais no desktop e **3.590 / 2.112** no WebGL, com um `LODGroup` para cada uma das cinco peças. Pacotes atualizados da revisão `e5a2a16` do `museu-virtual-3d`, com a frente amadeirada corrigida e sem a caixa seletora. O último nível permanece visível até altura relativa de 0,004; a inspeção força LOD0.
- MicroFlex: **16.242 / 9.272 / 4.208** triângulos no desktop e **10.556 / 5.278** no WebGL, com dois `LODGroup`s, atlas 2K/1K e colisores separados. Pacote da revisão `869cf9b` do `museu-virtual-3d`. O último nível usa altura relativa de 0,004 e a inspeção força LOD0.
- Telejogo: **11.816 / 5.908 / 3.626** triângulos no desktop e **5.908 / 4.138** no WebGL, com um `LODGroup`, atlas 2K/1K e colisor de caixa. O pacote ainda não tem revisão no `museu-virtual-3d`. O último nível usa altura relativa de 0,004 e a inspeção força LOD0.
- Patinho Feio: **30.316 / 14.380 / 5.164** triângulos no desktop e **12.156 / 5.164** no WebGL, com os 97 comandos nos dois primeiros níveis do desktop e no primeiro do WebGL. São dois `LODGroup`s, atlas 2K/1K no computador e 1K/512 no suporte e duas caixas de colisão. Pacote da revisão `0756b6d` do `museu-virtual-3d`. Usa as transições do manifesto, com descarte abaixo de 0,025: a peça tem quase 1,8 m de altura.
- O URP tem dois níveis de qualidade: `PC` (`Settings/PC_RPAsset`), padrão do desktop, e `Mobile` (`Settings/Mobile_RPAsset`), padrão do WebGL.
- Para gerar um build, use **File › Build Profiles**, escolha *Windows* ou *Web* e grave em `Builds/`, na raiz do repositório, que o Git ignora.

## Fluxo de trabalho

1. Crie uma branch a partir da `main`: `atr/06-unity` para integrar um objeto (a etapa 6 do `museu-virtual-3d`); `feat/<tema>`, `fix/<tema>` ou `docs/<tema>` para o resto (ex.: `feat/navegacao`).
2. **Cenas e prefabs mesclam mal**, mesmo sendo texto. Avise a equipe antes de editar uma cena ou um prefab compartilhado e prefira trabalhar em prefabs próprios, que depois entram na cena. Com o Smart Merge configurado (passo 6 de [Como começar](#como-começar)), boa parte dos conflitos se resolve sozinha.
3. Antes do PR, rode a cena no Play Mode e confira se o Console está sem erros.
4. Abra um Pull Request para a `main` com capturas de tela ou um vídeo curto e peça revisão de pelo menos uma pessoa.

**Commits:** mensagens curtas no imperativo, em português, com o código do objeto quando a mudança for de um objeto (`ATR: monta o prefab com LODGroup`) ou com o tipo da mudança nas demais (`feat: adiciona a navegação em primeira pessoa`).

**O que não entra:** `Library/`, `Temp/`, `Logs/`, `UserSettings/`, builds, os `.csproj`/`.slnx` gerados e as configurações de editor (`.vscode/`, `.idea/`); o `.gitignore` já cuida disso. Mudanças em `ProjectSettings/` e `Packages/` afetam todo mundo: commite-as separadas e explique no PR.

**Arquivos grandes:** como no `museu-virtual-3d`, evite commitar versões intermediárias pesadas; cada versão de um arquivo LFS ocupa espaço na cota da organização.
