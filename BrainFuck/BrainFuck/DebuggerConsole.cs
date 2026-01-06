using System;
using System.Text;
using System.Collections.Generic;

namespace BrainFuck
{
    public class DebuggerConsole
    {
        private readonly int window;
        private byte[]? lastSnapshot;
        private int lastPanelLines = 0;

        private int outLeft, outTop;
        private readonly int debugTop;
        private int _panelLineCursor = 2;

        public DebuggerConsole(int memoryWindow = 16)
        {
            window = Math.Max(2, memoryWindow);
            debugTop = Console.CursorTop;      
            outLeft = 0;
            outTop = debugTop + 10;          
            Console.SetCursorPosition(outLeft, outTop);
        }

        public void AppendOutput(char ch)
        {
            Console.SetCursorPosition(outLeft, outTop);
            Console.Write(ch);
            (outLeft, outTop) = Console.GetCursorPosition();
        }

        public void Frame(Context ctx, char cmd = '?', string _ = "")
        {
            var mem = ctx.Memory;
            var cells = mem.Cells;
            int ptr = mem.Pointer;

            var (start, end) = CalcWindowRange(ptr, cells.Count);
            ClearPreviousPanelArea();
            WriteLinePadded(debugTop + 0, $"PC={ctx.Pc}   Cmd='{cmd}'   Ptr={ptr}   Cell={cells[ptr]}   Cells={cells.Count}");
            WriteLinePadded(debugTop + 1, new string('-', Math.Max(10, Math.Min(80, PanelWidth()))));
            WriteNextPanelLine("Idx: " + BuildRange(start, end, i => i.ToString().PadLeft(4)));
            DrawValuesRow(start, end, ptr, cells);
            WriteNextPanelLine("Ptr: " + BuildRange(start, end, i => i == ptr ? "  ^ " : "    "));
            WriteNextPanelLine("");
            WriteNextPanelLine("enter an arrow to the next step | c to continue running | q to exit");

            lastPanelLines = 7;
            lastSnapshot = Snapshot(cells);
            _panelLineCursor = 2;

            Console.SetCursorPosition(outLeft, outTop);
        }

        private (int start, int end) CalcWindowRange(int ptr, int cellsCount)
        {
            int start = Math.Max(0, ptr - window);
            int end = Math.Min(cellsCount, ptr + window + 1);
            return (start, end);
        }

        private void ClearPreviousPanelArea()
        {
            int width = PanelWidth();
            for (int i = 0; i < lastPanelLines; i++)
            {
                Console.SetCursorPosition(0, debugTop + i);
                Console.Write(new string(' ', width));
            }
        }

        private void DrawValuesRow(int start, int end, int ptr, List<byte> cells)
        {
            int line = NextPanelLineIndex();
            Console.SetCursorPosition(0, debugTop + line);
            Console.Write("Val: ");
            for (int i = start; i < end; i++)
            {
                bool changed = lastSnapshot != null && i < lastSnapshot.Length && lastSnapshot[i] != cells[i];
                var prev = Console.ForegroundColor;
                if (i == ptr) Console.ForegroundColor = ConsoleColor.Cyan;
                else if (changed) Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write(cells[i].ToString().PadLeft(4));
                Console.ForegroundColor = prev;
            }
            Console.WriteLine();
            _panelLineCursor++;
        }

        private static string BuildRange(int start, int end, Func<int, string> f)
        {
            var sb = new StringBuilder();
            for (int i = start; i < end; i++) sb.Append(f(i));
            return sb.ToString();
        }

        private static byte[] Snapshot(List<byte> cells)
        {
            var arr = new byte[cells.Count];
            for (int i = 0; i < cells.Count; i++) arr[i] = cells[i];
            return arr;
        }

        private int NextPanelLineIndex() => _panelLineCursor;

        private void WriteNextPanelLine(string text)
        {
            WriteLinePadded(debugTop + _panelLineCursor, text);
            _panelLineCursor++;
        }

        private static void WriteLinePadded(int top, string text)
        {
            int width = PanelWidth();
            if (text.Length < width) text = text.PadRight(width);
            Console.SetCursorPosition(0, top);
            Console.WriteLine(text);
        }

        private static int PanelWidth() => Math.Max(1, Console.BufferWidth) - 1;
    }
}
