using System;

namespace PatinhoFeio
{
    // Store words in the hot path. The sidebar formats only the rows it displays.
    public struct TraceLine
    {
        internal Instruction Instruction;
        internal int Address, Operand, Next, Acc, Blocked;
        internal bool Keys;
        public string Note { get; internal set; }
        public long Revision { get; internal set; }
        public bool Executed => Note == null;
        public string Location => Hex(Address, 3);
        public string Result => Note ?? AssemblyText.Effect(this);
        public void Assembly(out string mnemonic, out string operand) =>
            AssemblyText.Format(Instruction, Operand, out mnemonic, out operand);

        internal static int Value(LogicWord word) => word.IsBinary ? word.ToInt() : -1;
        internal static string Hex(int value, int digits) =>
            value < 0 ? "?" : "/" + value.ToString(digits == 3 ? "X3" : "X2");

        internal TraceLine(LogicWord address, Instruction instruction, LogicWord operand, MachineState state, int blocked) : this()
        {
            Address = Value(address); Instruction = instruction; Operand = Value(operand);
            Next = Value(state.Ci); Acc = Value(state.Acc); Blocked = blocked;
        }

        internal bool SameInstruction(TraceLine other) => Executed && other.Executed &&
            Address == other.Address && Instruction.Code == other.Instruction.Code && Operand == other.Operand;
    }

    public sealed class PanelTrace
    {
        public const int MaxLines = 256;
        readonly TraceLine[] history = new TraceLine[MaxLines];
        readonly int[] slotByAddress = new int[4096];
        int head, activeSlot = -1;
        long runBoundary;
        bool singleStepping;
        public long Revision { get; private set; }
        public int Count { get; private set; }
        public int ActiveIndex => activeSlot < 0 ? -1 : (activeSlot - head + MaxLines) % MaxLines;

        public TraceLine this[int index]
        {
            get
            {
                if ((uint)index >= Count) throw new ArgumentOutOfRangeException(nameof(index));
                return history[(head + index) % MaxLines];
            }
        }

        int Append(TraceLine line)
        {
            int slot = (head + Count) % MaxLines;
            if (Count == MaxLines) head = (head + 1) % MaxLines;
            else Count++;
            if (slot == activeSlot) activeSlot = -1;
            history[slot] = line;
            return slot;
        }

        internal void Step(PanelMode mode)
        {
            if (singleStepping) return;
            Comment(mode == PanelMode.Is ? "Instrução única. Cada Partida executa uma ordem."
                : "Ciclo único. Cada Partida avança um ciclo da ordem.");
            singleStepping = true;
        }

        internal void Comment(string text, bool keys = false)
        {
            singleStepping = false;
            runBoundary = ++Revision;
            if (keys && Count > 0 && this[Count - 1].Keys) Count--;
            Append(new TraceLine { Note = text, Keys = keys, Revision = Revision });
        }

        internal void Record(TraceLine line)
        {
            line.Revision = ++Revision;
            if (line.Address >= 0)
            {
                int slot = slotByAddress[line.Address];
                // A slot may have been recycled or the visitor may have rewritten the code.
                if (history[slot].Revision > runBoundary && history[slot].SameInstruction(line))
                {
                    history[slot] = line;
                    activeSlot = slot;
                    return;
                }
            }
            activeSlot = Append(line);
            if (line.Address >= 0) slotByAddress[line.Address] = activeSlot;
        }
    }
}
