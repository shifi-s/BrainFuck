using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrainFuck.Commands
{
    public class EndLoopCommand : ICommand

    {
        public char Name { get; set; }

        public int MatchingIndex { get; set; }
        public void Execute(Context context)
        {
            if (context.Memory.GetValue() != 0)
                context.Pc = MatchingIndex + 1;
            else context.Pc++;

        }
    }
}
