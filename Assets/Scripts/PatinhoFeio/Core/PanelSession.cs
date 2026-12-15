using System;
using System.Collections.Generic;

namespace PatinhoFeio
{
    /// <summary>One museum computer with retained ferrite and no attached peripherals.</summary>
    public sealed class PanelSession
    {
        static IEnumerable<KeyValuePair<int, LogicWord>> TeachingImage()
        {
            var blocks = new (int address, byte[] bytes)[] {
                (0x010, new byte[] { 0x88, 0x85, 0x9D, 0x85, 0x00, 0x13 }), // Resident counter
                (0x040, new byte[] {
                    0x20, 0x63,  // ARM temp: save the sum
                    0x40, 0x61, 0x20, 0x60,  // previous = current
                    0x40, 0x63, 0x20, 0x61,  // current = sum
                    0x40, 0x62, 0xD8, 0xFF, 0x20, 0x62,  // remaining -= 1
                    0xB0, 0x59,  // PLAZ result
                    0x40, 0x60   // /052: CAR previous
                    // /054 SOM current and /056 PLA /040 are left for the visitor.
                }),
                (0x059, new byte[] { 0x40, 0x61, 0x9D }), // CAR current, PARE
                (0x060, new byte[] { 2, 3, 3 }), // Guided snapshot: three more sums reach F(7).
                (0x070, new byte[] {
                    0x88, 0xB0, 0x5B, 0x20, 0x62, // PNL 0, return zero immediately, else save n
                    0xDA, 1, 0x20, 0x60,          // previous = 1
                    0xDA, 0, 0x20, 0x61,          // current = F(0)
                    0x00, 0x52                    // first sum produces F(1)
                })
            };
            foreach (var block in blocks)
                for (int i = 0; i < block.bytes.Length; i++)
                    yield return new KeyValuePair<int, LogicWord>(block.address + i, LogicWord.Binary(8, block.bytes[i]));
        }

        static IEnumerable<KeyValuePair<int, LogicWord>> RetainedCells(FunctionalMemory memory)
        {
            for (int i = 0; i < 4096; i++) yield return new KeyValuePair<int, LogicWord>(i, memory[i]);
        }

        static LogicWord Bit(bool high) => LogicWord.Binary(1, high ? 1 : 0);
        readonly SystemInputs controls = new SystemInputs
        {
            Rc = LogicWord.Binary(12, 0), Increment = Bit(true), Protect = Bit(true)
        };
        SystemMachine system;
        public PanelTrace Trace { get; } = new PanelTrace();
        public bool Powered { get; private set; }
        public bool Running => Powered && Diagnostic == null && !system.Stopped;
        public string Diagnostic { get; private set; }
        public PanelMode Mode => system.Mode;
        public MachineState Registers => system.Core.Registers;
        public int Switches => controls.Rc.ToInt();
        public bool Sequential => controls.Increment == Bit(true);
        public bool Protected => controls.Protect == Bit(true);

        // Bit positions shared by the physical lenses and exposure counters.
        public const int Acc = 0, Ri = 8, Rd = 16, Ci = 24, Re = 36, Carry = 48,
            Overflow = 49, Halt = 50, Phase1 = 51, Rc = 58, External = 70;
        readonly int[] litTicks = new int[Rc];
        int frameTicks;

        public PanelSession() => PowerOn();

        public void PowerOn()
        {
            if (Powered) { Trace.Comment("Liga. A máquina já está ligada."); return; }
            var image = system == null ? TeachingImage() : RetainedCells(system.Core.Memory);
            var interfaces = new InterfaceState[15];
            for (int i = 0; i < interfaces.Length; i++) interfaces[i] = InterfaceState.Unknown();
            system = new SystemMachine(MachineState.Unknown(), image, interfaces);
            system.Core.InstructionCompleted = Trace.Record;
            Powered = true;
            ResetPanel();
            Trace.Comment("Painel ligado. As chaves formam um número em RC.");
        }

        public void PowerOff()
        {
            if (!Powered) { Trace.Comment("Desliga. A máquina já está desligada."); return; }
            ResetPanel(); // An interrupted ferrite transaction loses its guarantee.
            Powered = false;
            Trace.Comment("Desligou o painel. A memória de ferrite conserva os dados.");
        }

        public void Prepare()
        {
            if (!Powered) { Trace.Comment("Preparação requer o painel ligado."); return; }
            ResetPanel();
            Trace.Comment("Preparação. As chaves agora escolhem um endereço.");
        }

        void ResetPanel()
        {
            Diagnostic = null;
            frameTicks = 0;
            controls.Prepare = Bit(true);
            system.PrepareAtPanel(controls);
            controls.Prepare = Bit(false);
            Apply();
        }

        public void ToggleSwitch(int historicalIndex)
        {
            if (historicalIndex < 0 || historicalIndex > 11) throw new ArgumentOutOfRangeException(nameof(historicalIndex));
            controls.Rc = LogicWord.Binary(12, Switches ^ (1 << (11 - historicalIndex)));
            Apply();
            Trace.Comment($"Chaves em /{Switches:X3}. Última alteração em P({historicalIndex}).", keys: true);
        }
        public void ToggleIncrement()
        {
            controls.Increment = controls.Increment.Not(); Apply();
            Trace.Comment(Sequential ? "Sequencial. Ler ou gravar avança o endereço." : "Fixo. Ler ou gravar mantém o endereço.");
        }
        public void ToggleProtection()
        {
            controls.Protect = controls.Protect.Not(); Apply();
            Trace.Comment(Protected ? "Protegeu a memória de /F80 a /FFF." : "Liberou a escrita de /F80 a /FFF.");
        }
        public static string ModeName(PanelMode mode) => mode switch {
            PanelMode.Ce => "Endereçamento", PanelMode.Cp => "Armazenamento", PanelMode.Mp => "Exposição",
            PanelMode.Cs => "Ciclo único", PanelMode.Is => "Instrução única", PanelMode.Normal => "Normal", _ => "?"
        };
        bool CanCommand(string command)
        {
            if (Powered && Diagnostic == null) return true;
            Trace.Comment(command + (Powered ? " requer Preparação após a falha." : " requer o painel ligado."));
            return false;
        }
        public void Select(PanelMode mode)
        {
            if (!CanCommand(ModeName(mode))) return;
            Trace.Comment("Selecionou " + ModeName(mode) + ".");
            controls.Mode = mode; controls.Select = Bit(true); Pulse();
        }
        public void Start()
        {
            if (!CanCommand("Partida")) return;
            bool available = !Running;
            var address = Registers.Re;
            long protectedWrites = system.Core.Memory.ProtectedWrites;
            if (!available) Trace.Comment("Partida. A máquina já está em execução.");
            else if (Mode == PanelMode.Is || Mode == PanelMode.Cs) Trace.Step(Mode);
            else if (!FrontPanel.IsManual(Mode)) Trace.Comment("Partida em " + ModeName(Mode) + ".");
            controls.Start = Bit(true);
            Pulse();
            // CE, CP and MP occupy just one 2 µs cycle. Finish it inside the click
            // so the next key change cannot overtake a pending store on a fast UI.
            if (available && Running && system.Manual)
            {
                for (int i = 0; i < 40 && Running; i++) Tick();
                if (Diagnostic != null) return;
                string where = TraceLine.Hex(TraceLine.Value(address), 3);
                string data = TraceLine.Hex(TraceLine.Value(Registers.Rd), 2);
                switch (Mode)
                {
                    case PanelMode.Ce: Trace.Comment($"Partida. CI agora aponta para /{Switches:X3}."); break;
                    case PanelMode.Mp: Trace.Comment($"Leu {where}. RD mostra {data}."); break;
                    case PanelMode.Cp:
                        if (system.Core.Memory.ProtectedWrites != protectedWrites)
                            Trace.Comment($"Escrita bloqueada. {where} está protegida.");
                        else
                        {
                            var ins = Instruction.Decode(Registers.Rd);
                            string preview = "";
                            if (ins.Short)
                            {
                                AssemblyText.Format(ins, -1, out string name, out string operand);
                                preview = "\nComo instrução: " + name + (operand.Length > 0 ? " " + operand : "") + ".";
                            }
                            Trace.Comment($"Gravou {data} em {where}." + preview);
                        }
                        break;
                }
            }
        }
        public void Wait()
        {
            if (!CanCommand("Espera")) return;
            Trace.Comment(Running ? "Espera. Pediu uma pausa ao fim da instrução." : "Espera. A máquina está parada.");
            controls.Wait = Bit(true); Pulse();
        }
        public void Interrupt()
        {
            if (!CanCommand("Interrupção")) return;
            Trace.Comment("Pediu atendimento de interrupção pelo painel.");
            controls.Interrupt = Bit(true); Pulse();
        }

        void Apply()
        {
            if (Powered && Diagnostic == null) system.ApplyInputs(system.Core.NowNs, controls);
        }

        void Pulse()
        {
            Apply();
            if (Powered && Diagnostic == null) Tick();
            controls.Select = controls.Start = controls.Wait = controls.Interrupt = Bit(false);
            Apply();
            frameTicks = 0;
        }

        void Tick()
        {
            try { system.AdvanceTo(system.Core.NowNs + 50); }
            catch (MachineDiagnostic failure)
            {
                Diagnostic = failure.Message;
                Trace.Comment("Execução interrompida. Confira o endereço e os dados antes de dar Preparação.");
            }
        }

        ulong LampBits()
        {
            var r = Registers;
            ulong phases = system.Core.Active && !system.Manual ? 1UL << (Phase1 + (int)system.Core.Phase) : 0;
            return r.Acc.KnownOnes | ((ulong)r.Ri.KnownOnes << Ri) | ((ulong)r.Rd.KnownOnes << Rd)
                | ((ulong)r.Ci.KnownOnes << Ci) | ((ulong)r.Re.KnownOnes << Re)
                | ((ulong)r.V.KnownOnes << Carry) | ((ulong)r.T.KnownOnes << Overflow)
                | (Running ? 0 : 1UL << Halt) | phases;
        }

        public void RunFrame(int clocks)
        {
            frameTicks = 0;
            if (!Running || clocks <= 0) return;
            Array.Clear(litTicks, 0, litTicks.Length);
            ulong previous = LampBits();
            int since = 0;
            for (int i = 0; i < clocks && Running; i++)
            {
                Tick();
                ulong current = LampBits();
                if (current == previous) continue;
                Accumulate(previous, i + 1 - since);
                previous = current;
                since = i + 1;
            }
            Accumulate(previous, clocks - since);
            frameTicks = clocks;
        }

        void Accumulate(ulong mask, int ticks)
        {
            for (int bit = 0; mask != 0; bit++, mask >>= 1)
                if ((mask & 1) != 0) litTicks[bit] += ticks;
        }

        public float Brightness(int lamp)
        {
            if (!Powered || lamp == External) return 0;
            if (lamp >= Rc) return (Switches >> (lamp - Rc)) & 1;
            if (frameTicks == 0) return (LampBits() & (1UL << lamp)) == 0 ? 0 : 1;
            return (float)litTicks[lamp] / frameTicks;
        }
    }
}
