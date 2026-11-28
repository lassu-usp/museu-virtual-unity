using System.Runtime.CompilerServices;
using PatinhoFeio;
using UnityEngine;

namespace MuseuVirtual
{
    internal sealed partial class PatinhoPanelGuide
    {
        static readonly Color ConsolePaper = new Color(.072f, .095f, .095f);
        static readonly Color AddressInk = new Color(.59f, .78f, .75f);
        readonly ConditionalWeakTable<PanelTrace, TraceViewport> traceViews = new();
        GUIStyle traceTitle, code, addressStyle, comment;

        struct DisplayLine
        {
            public long Revision;
            public string Address, Code, Comment;
            public float Top, Height;
        }

        sealed class TraceViewport
        {
            public readonly DisplayLine[] Rows = new DisplayLine[PanelTrace.MaxLines];
            public long Revision;
            public int Count, LatestInstruction;
            public float Width, Height, Offset, Grab;
            public bool Follow = true;
        }

        void MeasureTrace(TraceViewport view, PanelTrace trace, float width)
        {
            bool resize = view.Width != width;
            bool refresh = view.Follow && view.Revision != trace.Revision;
            if (!resize && !refresh) return;
            view.Width = width;
            if (refresh)
            {
                view.Count = trace.Count; view.Revision = trace.Revision;
                view.LatestInstruction = trace.ActiveIndex;
            }
            float top = 8;
            for (int i = 0; i < view.Count; i++)
            {
                ref var row = ref view.Rows[i];
                bool changed = false;
                if (refresh)
                {
                    var entry = trace[i];
                    changed = row.Revision != entry.Revision;
                    if (changed)
                    {
                        row.Revision = entry.Revision;
                        row.Address = row.Code = null;
                        row.Comment = entry.Result;
                        if (entry.Executed)
                        {
                            entry.Assembly(out string mnemonic, out string operand);
                            row.Address = entry.Location;
                            row.Code = mnemonic + "  <color=#FFE9BF>" + operand + "</color>";
                        }
                    }
                }
                if (changed || resize)
                {
                    float lines = comment.CalcHeight(new GUIContent(row.Comment), width - 22);
                    row.Height = (row.Code != null ? 23 : 0) + Mathf.Ceil(lines) + 12;
                }
                row.Top = top;
                top += row.Height;
            }
            view.Height = top + 4;
        }

        void DrawAssembly(PanelTrace trace, Rect area, bool interactive)
        {
            if (traceTitle == null)
            {
                traceTitle = Type(18, Ink, true);
                code = Type(17, Brass, true); code.wordWrap = false; code.richText = true;
                addressStyle = Type(16, AddressInk); addressStyle.wordWrap = false;
                code.font = addressStyle.font = Resources.Load<Font>("PTF-RobotoMono");
                comment = Type(15, Muted); comment.alignment = TextAnchor.UpperLeft;
            }
            GUI.Label(new Rect(area.x, area.y, area.width, 24), "Assembly", traceTitle);
            var box = new Rect(area.x, area.y + 32, area.width, area.height - 32);
            Fill(box, ConsolePaper); Border(box, Rule);
            var clip = new Rect(box.x + 3, box.y + 3, box.width - 20, box.height - 6);
            var view = traceViews.GetValue(trace, _ => new TraceViewport());
            if (!view.Follow) GUI.Label(new Rect(area.xMax - 62, area.y, 62, 24), "Histórico", small);
            MeasureTrace(view, trace, clip.width);
            float end = Mathf.Max(0, view.Height - clip.height);
            if (end == 0) view.Follow = true;
            view.Offset = Mathf.Clamp(view.Offset, 0, end);
            if (view.Follow)
            {
                int active = trace.ActiveIndex;
                if (active < 0 || trace[active].Revision != trace.Revision) view.Offset = end;
                else
                {
                    var row = view.Rows[active];
                    float bottom = row.Top + row.Height + 4;
                    if (row.Top < view.Offset) view.Offset = Mathf.Max(0, row.Top - 4);
                    else if (bottom > view.Offset + clip.height) view.Offset = Mathf.Min(end, bottom - clip.height);
                }
            }
            int scrollId = GUIUtility.GetControlID(FocusType.Passive, box);
            if ((!interactive || end == 0) && GUIUtility.hotControl == scrollId) GUIUtility.hotControl = 0;
            if (end > 0)
            {
                float position = view.Offset;
                var ev = Event.current;
                if (interactive && ev.type == EventType.ScrollWheel && box.Contains(ev.mousePosition))
                {
                    position = Mathf.Clamp(position + ev.delta.y * 22, 0, end);
                    ev.Use();
                }
                var bar = new Rect(clip.xMax + 1, clip.y, 14, clip.height);
                // A thumb with a minimum height remains easy to grab on a long transcript.
                float thumb = Mathf.Max(30, bar.height * clip.height / view.Height);
                float travel = bar.height - thumb;
                float barPos = position / end * travel;
                float pointer = ev.mousePosition.y - bar.y;
                if (interactive && ev.type == EventType.MouseDown && ev.button == 0 && bar.Contains(ev.mousePosition))
                {
                    GUIUtility.hotControl = scrollId;
                    view.Grab = pointer >= barPos && pointer <= barPos + thumb ? pointer - barPos : thumb * .5f;
                    position = Mathf.Clamp01((pointer - view.Grab) / travel) * end;
                    ev.Use();
                }
                if (GUIUtility.hotControl == scrollId && (ev.type == EventType.MouseDrag || ev.type == EventType.MouseUp))
                {
                    position = Mathf.Clamp01((pointer - view.Grab) / travel) * end;
                    if (ev.type == EventType.MouseUp) GUIUtility.hotControl = 0;
                    ev.Use();
                }
                if (interactive && !Mathf.Approximately(position, view.Offset))
                {
                    view.Offset = position;
                    view.Follow = end - position < 1;
                }
                Fill(bar, ConsolePaper);
                Fill(new Rect(bar.center.x - 1, bar.y, 2, bar.height), Rule);
                Fill(new Rect(bar.center.x - 3, bar.y + view.Offset / end * travel, 6, thumb), Muted);
            }
            GUI.BeginGroup(clip);
            for (int i = 0; i < view.Count; i++)
            {
                ref var row = ref view.Rows[i];
                float y = row.Top - view.Offset;
                if (y + row.Height < 0) continue;
                if (y > clip.height) break;
                if (row.Code != null)
                {
                    if (i == view.LatestInstruction)
                        Mark(new Rect(1, y, clip.width - 2, row.Height - 5));
                    GUI.Label(new Rect(10, y, 55, 22), row.Address, addressStyle);
                    GUI.Label(new Rect(65, y, clip.width - 74, 22), row.Code, code);
                    y += 23;
                }
                GUI.Label(new Rect(10, y, clip.width - 22, row.Height - (row.Code != null ? 23 : 0)), row.Comment, comment);
            }
            GUI.EndGroup();
        }
    }
}
