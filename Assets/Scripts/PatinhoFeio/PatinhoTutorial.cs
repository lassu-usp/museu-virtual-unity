using System.Collections.Generic;
using PatinhoFeio;

namespace MuseuVirtual
{
    // Indices follow the physical controls bound by PatinhoPanel.
    internal enum PanelControl { Normal, Cycle, Instruction, Address, Store, Display, Wait, Interrupt,
        Start, Prepare, On, Off, Increment, Protection, FirstSwitch }
    internal enum PanelReading { Mode, Rc, Ci, Rd, Acc, Selector }

    internal sealed class PatinhoTutorial
    {
        readonly struct Action
        {
            public readonly PanelControl Control;
            public readonly PanelReading Reading;
            public readonly int Target;
            public readonly string Prompt;
            public readonly bool ChooseIndex;

            public Action(PanelControl control, PanelReading reading, string prompt, int target = -1, bool chooseIndex = false)
            { Control = control; Reading = reading; Prompt = prompt; Target = target; ChooseIndex = chooseIndex; }
        }

        sealed class Card
        {
            public readonly string Title, Text, Result;
            public readonly PanelReading Reading;
            public readonly Action[] Actions;
            public Card(string title, string text, string result, PanelReading reading, params Action[] actions)
            { Title = title; Text = text; Result = result; Reading = reading; Actions = actions; }
        }

        static Action Keys(int target) => new Action(PanelControl.FirstSwitch, PanelReading.Rc, null, target);
        static Action Press(PanelControl control, string prompt, PanelReading reading = PanelReading.Mode)
            => new Action(control, reading, prompt);
        static Action Start(string prompt, PanelReading reading) => Press(PanelControl.Start, prompt, reading);

        const int Handwritten = 5;
        static readonly Card[] Cards = {
            new Card("Como dar uma ordem ao Patinho?",
                "Aqui você conversa com o computador pelas chaves. Elas fornecem um número, os botões dizem o que fazer com ele e as luzes mostram o que aconteceu.",
                "Observe RC na lateral. É a leitura das doze chaves que você vai mover.", PanelReading.Rc),
            new Card("Encontre o programa na memória",
                "Imagine a memória como gavetas numeradas. O programa já guardado começa na gaveta /010. A barra indica como o Patinho escreve números. Para escolher essa gaveta, basta baixar a chave P(7).",
                "CI mostra /010. O computador já sabe onde buscar a primeira ordem.", PanelReading.Ci,
                Press(PanelControl.Prepare, "Clique em Preparação para escolher um endereço."), Keys(0x010),
                Start("Clique em Partida para copiar o endereço de RC para CI.", PanelReading.Ci)),
            new Card("Dê ao programa o número cinco",
                "Uma chave para baixo vale 1 naquela posição. P(9) vale quatro e P(11) vale um. Juntas, elas formam cinco. Veja RC mudar enquanto CI guarda o endereço escolhido.",
                "RC mostra /005 e CI continua em /010. O programa receberá cinco como entrada.", PanelReading.Rc, Keys(5)),
            new Card("Veja o computador somar um",
                "Normal escolhe a execução do programa. Partida põe a máquina em movimento. O programa lê as chaves, soma um e para. Procure o resultado em ACC, o acumulador.",
                "ACC mostra /06. As chaves ainda dizem cinco, mas o resultado da conta é seis.", PanelReading.Acc,
                Press(PanelControl.Normal, "Clique em Normal para selecionar a execução."),
                Start("Clique em Partida e acompanhe ACC.", PanelReading.Acc)),
            new Card("Retome a contagem e peça uma pausa",
                "Depois da parada, o programa repete duas ordens: somar um e voltar. Espera pausa a contagem ao fim da ordem atual. Em Instrução única você pode observar uma ordem por vez.",
                "O Patinho executou uma única ordem do laço e parou. Agora você vai escrever seu programa.", PanelReading.Acc,
                Start("Clique em Partida para retomar a contagem.", PanelReading.Acc),
                Press(PanelControl.Wait, "Observe ACC mudar e clique em Espera para parar.", PanelReading.Acc),
                Press(PanelControl.Instruction, "Clique em Instrução única."),
                Start("Clique em Partida para executar uma só ordem.", PanelReading.Ci)),
            new Card("De onde vem o próximo número?",
                "Fibonacci começa com 0 e 1. Some os dois últimos e descubra o próximo: 0, 1, 1, 2, 3… O Patinho já sabe guardar os termos. Você vai ensinar a somar e a voltar.",
                "CI marca /054, a primeira posição que você vai preencher.", PanelReading.Ci,
                Press(PanelControl.Prepare, "Clique em Preparação para escolher onde escrever."), Keys(0x054),
                Start("Aperte Partida para marcar /054.", PanelReading.Ci)),
            new Card("Escreva a soma",
                "Uma ordem pode ocupar duas gavetas. Na primeira, /60 manda somar. Na segunda, /61 indica onde buscar o número. No visor, essa dupla se lê SOM /061.",
                "A soma está gravada. CI avançou para /056, onde cabe a próxima ordem.", PanelReading.Ci,
                Press(PanelControl.Store, "Selecione Armazenamento."), Keys(0x60),
                Start("Aperte Partida para gravar /60, o código da soma.", PanelReading.Rd), Keys(0x61),
                Start("Aperte Partida para gravar /61, o endereço do termo.", PanelReading.Rd)),
            new Card("Feche o laço",
                "Em /040 o programa guarda a soma, troca o par de números e conta quantas voltas faltam. Escreva PLA /040 para que o Patinho volte até lá depois de somar.",
                "O salto está gravado. Agora o Patinho pode usar a mesma soma muitas vezes.", PanelReading.Rd,
                Keys(0), Start("Aperte Partida para gravar /00, o código do salto.", PanelReading.Rd),
                Keys(0x40), Start("Aperte Partida para gravar /40, o destino do salto.", PanelReading.Rd)),
            new Card("Confira o que ficou na memória",
                "Exposição permite ler o que você gravou. Em Fixo, o marcador fica na mesma gaveta. Em Sequencial, ele avança para a seguinte a cada leitura.",
                "Você leu /60 e /61 em gavetas vizinhas. Juntos, esses bytes dizem SOM /061.", PanelReading.Rd,
                Press(PanelControl.Address, "Selecione Endereçamento."), Keys(0x054),
                Start("Aperte Partida para voltar à soma em /054.", PanelReading.Ci),
                Press(PanelControl.Display, "Selecione Exposição."),
                Press(PanelControl.Increment, "Gire o seletor para Fixo.", PanelReading.Selector),
                Start("Aperte Partida. RD mostra /60 e CI permanece em /054.", PanelReading.Rd),
                Press(PanelControl.Increment, "Volte o seletor para Sequencial.", PanelReading.Selector),
                Start("Aperte Partida para reler /60 e avançar.", PanelReading.Ci),
                Start("Aperte Partida para ler o endereço usado pela soma.", PanelReading.Rd)),
            new Card("Experimente uma volta de perto",
                "Deixamos duas gavetas com os termos 2 e 3. Comece uma ordem antes da soma. Em Instrução única, cada Partida permite ver o que uma ordem fez.",
                "A ordem CAR trouxe o 2 para ACC. O 3 está na gaveta /061.", PanelReading.Acc,
                Press(PanelControl.Address, "Selecione Endereçamento."), Keys(0x052),
                Start("Aperte Partida para apontar CI para /052.", PanelReading.Ci),
                Press(PanelControl.Instruction, "Selecione Instrução única."),
                Start("Aperte Partida para trazer o primeiro termo para ACC.", PanelReading.Acc)),
            new Card("Quanto vai aparecer nas luzes?",
                "ACC guarda 2. A sua ordem SOM vai buscar o 3 e juntar os dois. Imagine quais luzes vão acender. Depois aperte Partida e procure SOM no visor de assembly.",
                "2 + 3 = 5. ACC mostra /05. As luzes de pesos quatro e um estão acesas.", PanelReading.Acc,
                Start("Aperte Partida para testar sua previsão.", PanelReading.Acc)),
            new Card("Siga o salto",
                "A próxima ordem é o PLA que você gravou. Observe CI ao apertar Partida. É esse salto que permite trocar o par e usar a soma outra vez.",
                "CI voltou a /040. ACC ainda guarda o 5 que o programa vai usar.", PanelReading.Ci,
                Start("Aperte Partida para executar o salto.", PanelReading.Ci)),
            new Card("Deixe o Patinho terminar",
                "O par passa a ser 3 e 5. Que números vêm depois? Selecione Normal para deixar a máquina repetir a soma e o salto até chegar ao termo de índice 7.",
                "3 + 5 = 8 e 5 + 8 = 13. O Patinho parou em /0D, que é 13 em decimal.", PanelReading.Acc,
                Press(PanelControl.Normal, "Selecione Normal para executar as próximas ordens em sequência."),
                Start("Aperte Partida e acompanhe o destaque no assembly.", PanelReading.Acc)),
            new Card("Escolha seu termo de Fibonacci",
                "Em /070, o programa lê das chaves a posição desejada, contando do zero. As quatro chaves da direita valem 8, 4, 2 e 1. Para pedir o termo 7, por exemplo, combine 4 + 2 + 1.",
                null, PanelReading.Acc,
                Press(PanelControl.Address, "Selecione Endereçamento para voltar ao início."), Keys(0x070),
                Start("Aperte Partida para marcar o início em /070.", PanelReading.Ci), Keys(0),
                Press(PanelControl.Normal, "Selecione Normal. Agora você vai escolher o índice."),
                new Action(PanelControl.Start, PanelReading.Rc, null, chooseIndex: true))
        };

        int card, action;
        string switchHint;
        public bool Active { get; private set; } = true;
        public bool Done => action == Cards[card].Actions.Length;
        public bool Last => card == Cards.Length - 1;
        public int Number => card + 1;
        public int Count => Cards.Length;
        public string Chapter => card < Handwritten ? "Programa residente" : "Gravar à mão";
        public string Title => Cards[card].Title;
        public string Text => Cards[card].Text;
        public PanelReading Reading => Done ? Cards[card].Reading : Current.Reading;
        Action Current => Cards[card].Actions[action];

        public void Begin() { Active = true; card = action = 0; switchHint = null; }
        public void End() => Active = false;

        // A processing-mode Partida/Espera may take several frames to settle.
        public bool CanContinue(PanelSession machine) => Active && Done && !machine.Running && machine.Diagnostic == null;
        public void Next(PanelSession machine)
        {
            if (!CanContinue(machine) || Last) return;
            card++;
            action = 0;
            SkipMatchingSwitches(machine);
        }

        void SkipMatchingSwitches(PanelSession machine)
        {
            if (!Done && Current.Target == machine.Switches) action++;
            switchHint = null;
        }

        public bool Allows(int index, PanelSession machine)
        {
            if (!Active) return true;
            if (Done) return false;
            if (machine.Running && Current.Control != PanelControl.Wait) return false;
            if (Current.ChooseIndex)
                return (index == (int)PanelControl.Start && machine.Switches <= 13) ||
                    (index >= (int)PanelControl.FirstSwitch + 8 && index < (int)PanelControl.FirstSwitch + 12);
            if (Current.Target < 0) return index == (int)Current.Control;
            int p = index - (int)PanelControl.FirstSwitch;
            return p >= 0 && p < 12 && ((machine.Switches ^ Current.Target) & (1 << (11 - p))) != 0;
        }

        public void AfterControl(int index, PanelSession machine)
        {
            if (!Active) return;
            if (Current.Target < 0 && (!Current.ChooseIndex || index == (int)PanelControl.Start)) action++;
            SkipMatchingSwitches(machine);
        }

        public string Hint(PanelSession machine)
        {
            if (Done)
            {
                if (machine.Running) return "Acompanhe as luzes enquanto a ordem termina.";
                if (!Last) return Cards[card].Result;
                if (machine.Diagnostic != null || !machine.Registers.Acc.IsBinary) return "O resultado em ACC está indeterminado.";
                int result = machine.Registers.Acc.ToInt();
                return switchHint ??= $"Para o índice {machine.Switches}, ACC mostra /{result:X2}. Em decimal, o resultado é {result}.";
            }
            if (Current.ChooseIndex)
                return switchHint ??= machine.Switches <= 13
                    ? $"Índice {machine.Switches}. Ajuste as chaves de 0 a 13 e aperte Partida para calcular."
                    : $"Índice {machine.Switches}. Esse termo passa de 255. Escolha um índice de 0 a 13.";
            if (Current.Target < 0) return Current.Prompt;
            if (switchHint != null) return switchHint;
            var raise = new List<string>();
            var lower = new List<string>();
            for (int p = 0; p < 12; p++)
            {
                if (!Allows((int)PanelControl.FirstSwitch + p, machine)) continue;
                ((Current.Target & (1 << (11 - p))) == 0 ? raise : lower).Add($"P({p})");
            }
            var moves = new List<string>();
            if (raise.Count > 0) moves.Add("levante " + string.Join(", ", raise));
            if (lower.Count > 0) moves.Add("baixe " + string.Join(", ", lower));
            return switchHint = $"Para formar /{Current.Target:X3}, " + string.Join(" e ", moves) + ".";
        }
    }
}
