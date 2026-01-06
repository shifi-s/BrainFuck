using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrainFuck.Commands
{
    public class IncrementCommand : ICommand
    {
        public char Name { get; set; }

        public void Execute(Context context)
        {
            int val = context.Memory.GetValue();
            context.Memory.SetValue((byte)(val + 1));
            context.Pc++;
        }
    }
}
