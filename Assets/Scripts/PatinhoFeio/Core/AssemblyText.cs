using static PatinhoFeio.TraceLine;

namespace PatinhoFeio
{
    internal static class AssemblyText
    {
        static readonly string[] ShortNames = { "LIMP0", "UM", "CMP1", "CMP2", "LIM", "INC", "UNEG", "LIMP1" };
        static readonly string[] Shifts = { "DD", "DDV", "GD", "GDV", "DE", "DEV", "GE", "GEV", "DDS" };

        internal static void Format(Instruction ins, int data, out string mnemonic, out string operand)
        {
            operand = "";
            switch (ins.Op)
            {
                case Operation.Group1:
                    if (ins.Code < 0x88) { mnemonic = ShortNames[ins.Code & 7]; return; }
                    mnemonic = "PNL"; operand = (ins.Code & 7).ToString(); return;
                case Operation.FlagTest:
                    mnemonic = (ins.Code & 4) == 0 ? "ST" : "SV";
                    if ((ins.Code & 1) != 0) mnemonic += "M";
                    operand = ((ins.Code >> 1) & 1).ToString(); return;
                case Operation.Shift:
                    if (data < 0 || data >> 4 >= Shifts.Length) { mnemonic = "?"; return; }
                    mnemonic = Shifts[data >> 4];
                    int bits = data & 15, count = 0;
                    while (bits != 0) { bits &= bits - 1; count++; }
                    operand = count.ToString(); return;
                case Operation.Io:
                    if (data < 0) { mnemonic = "?"; return; }
                    var io = IoRequest.Decode(ins.Code & 15, LogicWord.Binary(8, data));
                    mnemonic = io switch {
                        IoOperation.Input => "ENTR", IoOperation.Output => "SAI",
                        IoOperation.TestNoPending or IoOperation.TestOk or IoOperation.TestReady => "SAL",
                        IoOperation.Invalid => "?", _ => "FNC"
                    };
                    operand = Hex(((ins.Code & 15) << 4) | (data & 15), 2); return;
                case Operation.Unknown: mnemonic = "?"; return;
                default:
                    mnemonic = ins.Op.ToString().ToUpperInvariant();
                    if (ins.Memory) operand = data < 0 ? "?" : Hex(((ins.Code & 15) << 8) | data, 3);
                    else if (!ins.Short) operand = Hex(data, 2);
                    return;
            }
        }

        internal static string Effect(TraceLine line)
        {
            if (line.Blocked >= 0) return "Memória protegida em " + Hex(line.Blocked, 3) + ". Escrita bloqueada.";
            string acc = line.Acc < 0 ? "indeterminado" : line.Acc.ToString();
            string next = Hex(line.Next, 3);
            switch (line.Instruction.Op)
            {
                case Operation.Group1:
                    if (line.Instruction.Code == 0x85) return "Somou um. ACC vale " + acc + ".";
                    if (line.Instruction.Code == 0x88 || line.Instruction.Code == 0x8F)
                        return "Leu as chaves. ACC recebeu " + acc + ".";
                    if (line.Instruction.Code == 0x84) return "Limpou Vai-Um e Transbordo.";
                    break;
                case Operation.Pare: return "O Patinho parou. ACC vale " + acc + ".";
                case Operation.Esp: return "O Patinho entrou em espera.";
                case Operation.Cari: return "Carregou " + acc + " no acumulador.";
                case Operation.Somi: case Operation.Som: case Operation.Somx:
                    return "Somou ao acumulador. ACC agora vale " + acc + ".";
                case Operation.Pla: case Operation.Plax: return "Saltou para " + next + ".";
                case Operation.Pug: return "Guardou o retorno. A execução segue em " + next + ".";
                case Operation.Plan: case Operation.Plaz: case Operation.Sus: case Operation.FlagTest:
                    return "Após o teste, a próxima instrução está em " + next + ".";
                case Operation.Pul: return "Saiu do atendimento. A execução segue em " + next + ".";
                case Operation.Ind: return "Selecionou endereçamento indireto para a próxima ordem.";
                case Operation.Inib: return "Bloqueou o atendimento de interrupções.";
                case Operation.Perm: return "Habilitou o atendimento de interrupções.";
                case Operation.Arm: case Operation.Armx: return "Gravou o valor de ACC na memória.";
                case Operation.Io: return "Operou o canal. A próxima instrução está em " + next + ".";
            }
            return "ACC agora vale " + acc + ".";
        }
    }
}
