using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrainFuck.Commands
{
    public class OutputCommand : ICommand
    {
        public char Name { get; set; }

        public void Execute(Context context)
        {
            byte val = context.Memory.GetValue();
            context.OutputChar((char)val);
            context.Pc++;
        }
    }
}
