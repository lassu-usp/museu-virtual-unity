using PatinhoFeio;
using UnityEngine;

namespace MuseuVirtual
{
    internal sealed partial class PatinhoPanelGuide
    {
        static readonly Color Paper = new Color(.10f, .13f, .13f);
        static readonly Color Surface = new Color(.14f, .18f, .18f);
        static readonly Color Ink = new Color(1f, .96f, .85f);
        static readonly Color Muted = new Color(.78f, .80f, .74f);
        static readonly Color Brass = new Color(.93f, .72f, .40f);
        static readonly Color Rule = new Color(.33f, .38f, .35f);
        GUIStyle title, heading, body, small, register, key, action, primary;
        readonly string[] values = new string[4];
        int lastRc = -1;
        LogicWord lastCi, lastRd, lastAcc;
        Vector2 scroll;
        float manualWidth;
        readonly float[] sectionHeights = new float[PatinhoManual.Sections.Length];
        float documentHeight;

        static GUIStyle Type(int size, Color color, bool bold = false)
        {
            var style = new GUIStyle(GUI.skin.label) { fontSize = size, wordWrap = true,
                padding = new RectOffset(), alignment = TextAnchor.MiddleLeft,
                fontStyle = bold ? FontStyle.Bold : FontStyle.Normal };
            style.normal.textColor = color;
            return style;
        }

        void Styles()
        {
            if (title != null) return;
            title = Type(30, Ink, true); heading = Type(23, Ink, true); body = Type(18, Ink);
            body.richText = true;
            small = Type(15, Muted); register = Type(20, Brass, true);
            key = Type(14, Brass, true); key.alignment = TextAnchor.MiddleCenter;
            action = Type(16, Ink, true); action.alignment = TextAnchor.MiddleCenter;
            primary = new GUIStyle(action); primary.normal.textColor = Paper;
        }

        static void Fill(Rect r, Color c)
        {
            var old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;
        }

        static void Border(Rect r, Color c, float thickness = 1f)
        {
            Fill(new Rect(r.x, r.y, r.width, thickness), c);
            Fill(new Rect(r.x, r.yMax - thickness, r.width, thickness), c);
            Fill(new Rect(r.x, r.y, thickness, r.height), c);
            Fill(new Rect(r.xMax - thickness, r.y, thickness, r.height), c);
        }

        bool Button(Rect r, string label, string shortcut = null, bool prominent = false)
        {
            bool hover = GUI.enabled && r.Contains(Event.current.mousePosition);
            Fill(r, prominent ? (hover ? Ink : Brass) : (hover ? Rule : Surface));
            Border(r, hover || prominent ? Brass : Rule);
            bool clicked = GUI.Button(r, GUIContent.none, GUIStyle.none);
            if (shortcut == null) GUI.Label(r, label, prominent ? primary : action);
            else
            {
                var cap = new Rect(r.x + 9, r.y + 6, shortcut.Length == 1 ? 28 : 80, r.height - 12);
                Border(cap, Rule);
                GUI.Label(cap, shortcut, key);
                GUI.Label(new Rect(cap.xMax + 12, r.y, r.xMax - cap.xMax - 16, r.height), label, body);
            }
            return clicked;
        }

        static string Hex(LogicWord word) => word.IsBinary ?
            "/" + word.ToInt().ToString(word.Width == 12 ? "X3" : "X2") : "?";

        void ReadRegisters(PanelSession machine)
        {
            var r = machine.Registers;
            if (lastRc != machine.Switches) values[0] = "/" + machine.Switches.ToString("X3");
            if (values[1] == null || lastCi != r.Ci) values[1] = Hex(r.Ci);
            if (values[2] == null || lastRd != r.Rd) values[2] = Hex(r.Rd);
            if (values[3] == null || lastAcc != r.Acc) values[3] = Hex(r.Acc);
            lastRc = machine.Switches; lastCi = r.Ci; lastRd = r.Rd; lastAcc = r.Acc;
        }

        static void Mark(Rect r)
        {
            Fill(r, new Color(Brass.r, Brass.g, Brass.b, .09f));
            Fill(new Rect(r.x, r.y + 2, 2, r.height - 4), Brass);
        }

        void DrawSidebar(PatinhoPanel panel, MuseumVisitor visitor, float edge, float height)
        {
            float w = PatinhoPanel.GuideWidth, x = edge + 20, inner = w - 40;
            Fill(new Rect(edge, 0, w, height), Paper);
            Fill(new Rect(edge, 0, 2, height), Rule);
            GUI.Label(new Rect(x, 18, inner, 42), "Patinho Feio", title);
            var machine = panel.Machine;
            var tutorial = panel.Tutorial;
            bool guided = tutorial.Active && !panel.ManualOpen;
            void Highlight(Rect line, PanelReading field)
            { if (guided && tutorial.Reading == field) Mark(line); }
            var mode = new Rect(x - 5, 68, inner + 5, 30);
            Highlight(mode, PanelReading.Mode);
            GUI.Label(new Rect(x, 68, inner, 30), machine.Powered ?
                PanelSession.ModeName(machine.Mode) + (machine.Running ? "   ·   Em execução" : "   ·   Parado") : "Desligado", body);
            ReadRegisters(machine);
            void Field(int i, string name, PanelReading field, float left, float top)
            {
                Highlight(new Rect(left - 5, top, inner * .5f - 5, 29), field);
                GUI.Label(new Rect(left, top, 50, 29), name, register);
                GUI.Label(new Rect(left + 51, top, 69, 29), machine.Powered ? values[i] : "—", register);
            }
            Field(0, "RC", PanelReading.Rc, x, 107);
            Field(1, "CI", PanelReading.Ci, x + inner * .5f, 107);
            Field(2, "RD", PanelReading.Rd, x, 138);
            Field(3, "ACC", PanelReading.Acc, x + inner * .5f, 138);
            Highlight(new Rect(x - 5, 181, inner + 5, 28), PanelReading.Selector);
            GUI.Label(new Rect(x, 181, inner, 28), (machine.Sequential ? "Sequencial" : "Fixo") +
                "   ·   Memória " + (machine.Protected ? "protegida" : "liberada"), small);
            Fill(new Rect(x, 220, inner, 1), Brass);
            float y = height - (tutorial.Active ? 162 : 212);
            DrawAssembly(machine.Trace, new Rect(x, 236, inner, y - 250), !panel.ManualOpen);
            if (Button(new Rect(x, y, inner, 42), panel.Zoomed ? "Ver painel inteiro" : "Ampliar painel", "Z")) panel.ToggleZoom();
            y += 50;
            if (Button(new Rect(x, y, inner, 42), "Voltar à sala", "E ou ESC")) visitor.EndInspection();
            y += 50;
            if (!tutorial.Active)
            {
                if (Button(new Rect(x, y, inner, 42), "Ver tutorial", "T")) panel.ReplayTutorial();
                y += 50;
            }
            if (Button(new Rect(x, y, inner, 42), "Ver manual", "M")) panel.OpenManual();
        }

        static Vector2 GuiPoint(Vector2 screen, float scale)
            => new Vector2(screen.x / scale, (Screen.height - screen.y) / scale);

        void DrawTargets(PatinhoPanel panel, float scale)
        {
            var tutorial = panel.Tutorial;
            float pitch = Vector2.Distance(panel.ControlPoint((int)PanelControl.FirstSwitch),
                panel.ControlPoint((int)PanelControl.FirstSwitch + 1)) / scale;
            float radius = Mathf.Clamp(pitch * .42f, 7f, 18f);
            for (int i = 0; i < panel.ControlCount; i++)
            {
                if (!tutorial.Allows(i, panel.Machine)) continue;
                Vector2 p = GuiPoint(panel.ControlPoint(i), scale);
                var outline = new Rect(p.x - radius, p.y - radius, radius * 2, radius * 2);
                Border(new Rect(outline.x - 1, outline.y - 1, outline.width + 2, outline.height + 2), Paper, 2);
                Border(outline, Brass, 2);
            }
            int first, last;
            switch (tutorial.Reading)
            {
                case PanelReading.Ci: first = PanelSession.Ci; last = first + 11; break;
                case PanelReading.Acc: first = PanelSession.Acc; last = first + 7; break;
                case PanelReading.Rd: first = PanelSession.Rd; last = first + 7; break;
                case PanelReading.Rc: first = PanelSession.Rc; last = first + 11; break;
                case PanelReading.Mode: first = last = PanelSession.Halt; break;
                default: return;
            }
            Vector2 a = GuiPoint(panel.LampPoint(first), scale), b = GuiPoint(panel.LampPoint(last), scale);
            Fill(new Rect(Mathf.Min(a.x, b.x) - 4, Mathf.Max(a.y, b.y) + 6, Mathf.Abs(a.x - b.x) + 8, 2), Brass);
        }

        void DrawTutorial(PatinhoPanel panel, float edge, float height)
        {
            var tutorial = panel.Tutorial;
            float top = height - PatinhoPanel.TutorialHeight;
            Fill(new Rect(0, top, edge, PatinhoPanel.TutorialHeight), Paper);
            float w = Mathf.Min(edge - 32, 1050), x = (edge - w) / 2, y = top + 8;
            var card = new Rect(x, y, w, PatinhoPanel.TutorialHeight - 16);
            Fill(card, Surface); Border(card, Rule);
            x += 20; w -= 40;
            GUI.Label(new Rect(x, y + 10, w - 175, 21), $"{tutorial.Chapter}   ·   {tutorial.Number} de {tutorial.Count}", small);
            GUI.Label(new Rect(x, y + 34, w - 160, 32), tutorial.Title, heading);
            GUI.Label(new Rect(x, y + 68, w, 58), tutorial.Text, body);
            Fill(new Rect(x, y + 132, w, 1), Rule);
            bool ready = tutorial.CanContinue(panel.Machine);
            GUI.Label(new Rect(x, y + 137, ready ? w - 170 : w, 40), tutorial.Hint(panel.Machine), body);
            if (Button(new Rect(card.xMax - 156, y + 12, 136, 33), "Pular tutorial")) panel.EndTutorial();
            else if (ready && Button(new Rect(card.xMax - 175, y + 139, 155, 34),
                tutorial.Last ? "Concluir tutorial" : "Continuar", prominent: true)) panel.ContinueTutorial();
        }

        void DrawManual(PatinhoPanel panel, float width, float height)
        {
            Fill(new Rect(0, 0, width, height), new Color(.02f, .03f, .03f, .76f));
            float w = Mathf.Min(width - 80, 770), h = Mathf.Min(height - 64, 790);
            var card = new Rect((width - w) / 2, (height - h) / 2, w, h);
            Fill(card, Paper); Border(card, Brass);
            float x = card.x + 30, y = card.y;
            GUI.Label(new Rect(x, y + 15, w - 60, 22), "Patinho Feio", small);
            GUI.Label(new Rect(x, y + 37, w - 60, 40), "Manual de operação", title);
            GUI.Label(new Rect(card.xMax - 118, y + 44, 90, 25), "Role para ler", small);
            var viewport = new Rect(x, y + 96, w - 60, h - 173);
            float textWidth = viewport.width - 30;
            if (manualWidth != textWidth)
            {
                manualWidth = textWidth; documentHeight = 0;
                for (int i = 0; i < sectionHeights.Length; i++)
                {
                    sectionHeights[i] = body.CalcHeight(new GUIContent(PatinhoManual.Sections[i].text), textWidth);
                    documentHeight += 40 + sectionHeights[i] + 26;
                }
            }
            scroll = GUI.BeginScrollView(viewport, scroll, new Rect(0, 0, textWidth, documentHeight), false, true);
            float pos = 0;
            for (int i = 0; i < sectionHeights.Length; i++)
            {
                var section = PatinhoManual.Sections[i];
                Fill(new Rect(0, pos, textWidth, 1), Rule);
                GUI.Label(new Rect(0, pos + 4, textWidth, 32), section.heading, heading);
                GUI.Label(new Rect(0, pos + 40, textWidth, sectionHeights[i]), section.text, body);
                pos += 40 + sectionHeights[i] + 26;
            }
            GUI.EndScrollView();
            if (Button(new Rect(x, card.yMax - 60, 245, 40), "Fechar o manual", "E / ESC")) panel.CloseManual();
        }

        public void Draw(PatinhoPanel panel, MuseumVisitor visitor)
        {
            Styles();
            float scale = PatinhoPanel.UiScale, width = Screen.width / scale, height = Screen.height / scale;
            GUI.matrix = Matrix4x4.identity;
            var ev = Event.current;
            Vector2 mouse = ev.mousePosition;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float edge = width - PatinhoPanel.GuideWidth;
            bool modal = panel.ManualOpen;
            GUI.enabled = !modal;
            DrawSidebar(panel, visitor, edge, height);
            GUI.enabled = true;
            if (!panel.Operating) return;
            if (panel.ManualOpen)
            {
                if (panel.InTutorial) Fill(new Rect(0, height - PatinhoPanel.TutorialHeight, edge, PatinhoPanel.TutorialHeight), Paper);
                DrawManual(panel, width, height);
                return;
            }
            scroll = Vector2.zero;
            int hover = panel.Pick(new Vector2(mouse.x, Screen.height - mouse.y));
            if (panel.Tutorial.Active)
            {
                GUI.BeginGroup(new Rect(0, 0, edge, height - PatinhoPanel.TutorialHeight));
                DrawTargets(panel, scale);
                GUI.EndGroup();
                DrawTutorial(panel, edge, height);
            }
            else if (panel.Machine.Diagnostic != null || !panel.Machine.Powered || hover >= 0)
            {
                string hint = panel.Machine.Diagnostic != null ? "Execução interrompida. Aperte Preparação e confira o endereço e os bytes." :
                    hover >= 0 ? panel.Label(hover) : "Pressione Liga para retomar.";
                var r = new Rect(16, height - 46, Mathf.Min(edge - 32, body.CalcSize(new GUIContent(hint)).x + 32), 34);
                Fill(r, Paper); GUI.Label(new Rect(r.x + 12, r.y, r.width - 16, r.height), hint, body);
            }
            if (hover >= 0 && ev.type == EventType.MouseDown && ev.button == 0)
            {
                panel.Operate(hover);
                ev.Use();
            }
        }
    }
}
