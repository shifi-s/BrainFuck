using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrainFuck.Commands
{
    public class IfOpenCommand : ICommand
    {
        public char Name { get; set; }

        public int ElseOrEndIndex {  get; set; }
        public void Execute(Context context)
        {
            if (context.Memory.GetValue() != 0)
                context.Pc++;
            else context.Pc = ElseOrEndIndex + 1;    
        }
    }
}
