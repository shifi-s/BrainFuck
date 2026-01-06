using BrainFuck.Commands;
using System;
using System.Text;
using System.Threading;

namespace BrainFuck
{
    public class DebuggInterpretor: Interpretor
    {
        
        private readonly DebuggerConsole console= new();
        private readonly int delayMs;
        private bool runContinuously = false;
        public DebuggInterpretor(Code code, int delayMs = 30) : base(code) { 
            context.OutputChar = console.AppendOutput;
            this.delayMs=delayMs; }
        protected override void BeforeStep(ICommand cmd)
        {
            if (runContinuously)
            {
                return;
            }

            char symbol = cmd.Name;
            
            console.Frame(context, symbol);

            WaitForArrowOrCommand();
        }
        private void HandleRunPacing()
        {
            if (runContinuously)
            {
                if (delayMs > 0) Thread.Sleep(delayMs);
            }
            else
            {
                WaitForArrowOrCommand();
            }
        }
        private void WaitForArrowOrCommand()
        {
            while (true)
            {
                var key = Console.ReadKey(intercept: true).Key;

                if (key is ConsoleKey.LeftArrow or ConsoleKey.RightArrow
                    or ConsoleKey.UpArrow or ConsoleKey.DownArrow)
                {
                    return;
                }

                if (key == ConsoleKey.C)
                {
                    runContinuously = true;
                    return;
                }
                if (key == ConsoleKey.Q)
                {
                    quit=true;
                    return;
                }
            }
        }
    }
}
