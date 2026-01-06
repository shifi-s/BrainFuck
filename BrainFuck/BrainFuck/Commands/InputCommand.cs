using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrainFuck.Commands
{
    public class InputCommand : ICommand
    {
        public char Name { get; set; }

        public void Execute(Context context)
        {
            char c = char.Parse(Console.ReadLine()!);
            context.Memory.SetValue((byte)c);
            context.Pc++;
        }
    }
}
