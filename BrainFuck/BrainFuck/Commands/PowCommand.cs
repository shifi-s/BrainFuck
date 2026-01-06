using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrainFuck.Commands
{
    public class PowCommand : ICommand
    {

        public char Name { get; set; }

        public void Execute(Context context)
        {
            int num = context.Memory.GetValue();
            context.Memory.MoveRight();
            int pow = context.Memory.GetValue();
            context.Memory.MoveRight();
            context.Memory.SetValue((byte)Math.Pow(num, pow));
            context.Pc++;
        }
    }
}
