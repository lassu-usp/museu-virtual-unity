namespace MuseuVirtual
{
    internal static class PatinhoManual
    {
        // Each entry is one scrollable section. Codes follow the museum's M1977 decoder.
        internal static readonly (string heading, string text)[] Sections = {
            ("Ler o painel",
                "Cada uma das 12 chaves fornece um bit. Para baixo vale 1, para cima vale 0. Leia da esquerda para a direita em grupos de quatro, com pesos 8, 4, 2 e 1. Some os pesos das chaves baixadas em cada grupo.\n\n" +
                "A barra indica hexadecimal. Depois de 9 vêm A, B, C, D, E e F (dez a quinze). Assim, 1001 1101 representa /9D. Um endereço usa três dígitos, de /000 a /FFF. Cada uma das 4096 posições guarda um byte, de /00 a /FF."),
            ("O que as luzes mostram",
                "<b>RC</b> reúne as doze chaves. <b>CI</b> indica onde a máquina vai buscar a próxima ordem. <b>RE</b> aponta a posição de memória acessada.\n" +
                "<b>RD</b> mostra o byte transferido de ou para a memória. <b>RI</b> guarda o código da instrução. <b>ACC</b> é o acumulador, onde ficam operandos e resultados. Um <b>?</b> na lateral indica um valor ainda indeterminado.\n" +
                "<b>Vai-Um</b> indica o transporte para fora dos oito bits numa soma. <b>Transbordo</b> indica que o resultado com sinal ultrapassou a faixa de −128 a 127. Os pilotos de fase acompanham os ciclos internos."),
            ("Escolher o que Partida faz",
                "<b>Endereçamento</b> copia RC para CI e RE. Use-o para escolher onde começar a ler, gravar ou executar.\n" +
                "<b>Armazenamento</b> grava os oito bits da direita de RC na posição indicada por RE. <b>Exposição</b> lê essa posição para RD. Em <b>Sequencial</b>, o endereço avança depois de cada gravação ou leitura. Em <b>Fixo</b>, fica na mesma posição.\n" +
                "<b>Normal</b> executa a partir de CI. <b>Instrução única</b> executa uma instrução por Partida. <b>Ciclo único</b> avança um ciclo de máquina por Partida. Uma instrução pode ocupar vários ciclos."),
            ("Parar e proteger a memória",
                "<b>Espera</b> pede uma pausa ao fim da instrução. <b>Preparação</b> interrompe imediatamente e seleciona Endereçamento. Se houver uma operação de memória em curso, a posição pode ficar indeterminada.\n" +
                "<b>Protegida</b> bloqueia a escrita nas últimas 128 posições (/F80 a /FFF). <b>Liberada</b> permite escrever ali. Liga e Desliga conservam o conteúdo da ferrite durante a visita. <b>Interrupção</b> solicita atendimento pelo canal zero e depende de habilitação e de uma rotina instalada. Os periféricos estão desconectados nesta montagem."),
            ("Como ler uma instrução",
                "O computador busca um ou dois bytes a partir de CI. O primeiro escolhe a operação. Algumas instruções usam o segundo como valor ou como parte de um endereço.\n\n" +
                "<b>Painel e acumulador</b>   /88 (PNL 0) copia os oito bits baixos de RC para ACC. /85 (INC) soma um a ACC. /9D (PARE) suspende a execução até a próxima Partida. Cada uma ocupa um byte.\n\n" +
                "<b>Valores imediatos</b>   /DA /05 (CARI) carrega cinco em ACC. /D8 /01 (SOMI) soma um. /D2 e /D4 aplicam XOR e NAND entre ACC e o byte seguinte.\n\n" +
                "<b>Acesso à memória</b>   /40 /30 (CAR) lê a posição /030 para ACC. /20 /30 (ARM) grava ACC ali. /60 /30 (SOM) soma o conteúdo de /030 a ACC. O primeiro dígito escolhe a operação e os três seguintes formam o endereço.\n\n" +
                "<b>Desvios</b>   /00 /13 (PLA) faz CI voltar a /013. PLAZ desvia se ACC for zero e PLAN, se o bit de sinal estiver ligado. Há também formas indexadas, instruções de deslocamento e comandos de entrada e saída."),
            ("Fibonacci · execute com outro índice",
                "<b>Complete o laço.</b> A partir de /054, grave /60 /61 e /00 /40 em Sequencial. São as ordens SOM /061 e PLA /040 do tutorial. Uma vez gravadas, elas ficam na ferrite durante a visita.\n\n" +
                "<b>Escolha o termo.</b> Em Endereçamento, forme /070 e aperte Partida. Ajuste as chaves para o índice desejado, de 0 a 13. Em Normal, aperte Partida. Por exemplo, com índice 7 a máquina para com /0D em ACC (13 em decimal). Para outra entrada, volte a /070.\n\n" +
                "<b>Acompanhe uma volta.</b> /060 e /061 guardam o par, /062 conta as somas restantes e /063 guarda a soma enquanto o par muda. O salto volta a /040. Quando a contagem zera, PLAZ leva à leitura do resultado e PARE encerra. O termo 13 vale 233. O termo 14 vale 377 e já precisaria de mais de oito bits."),
            ("Experiência livre · grave e confira",
                "<b>1. Escolha o início.</b> Aperte Preparação, forme /030 e aperte Partida. Deixe o seletor em Sequencial e escolha Armazenamento.\n" +
                "<b>2. Escreva cinco bytes.</b> Forme /DA, /05, /D8, /01 e /9D, nessa ordem, apertando Partida a cada byte. São três instruções: carregar cinco, somar um e parar.\n" +
                "<b>3. Confira.</b> Em Endereçamento, forme /030 e aperte Partida. Em Exposição, aperte Partida cinco vezes e acompanhe a sequência em RD.\n" +
                "<b>4. Execute.</b> Enderece /030 outra vez. Selecione Instrução única e aperte Partida três vezes. ACC passa por /05 e /06. No fim, CI marca /035. Para repetir, volte a endereçar /030.\n\n" +
                "O exemplo residente de /010 foi criado para o museu. O carregador histórico que ocupava /F80 é outro programa, hoje perdido.")
        };
    }
}
