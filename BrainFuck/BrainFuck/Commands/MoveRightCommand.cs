using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrainFuck.Commands
{
    public class MoveRightCommand : ICommand
    {
        public char Name { get; set; }

        public void Execute(Context context)
        {
            context.Memory.MoveRight();
            context.Pc++;
        }
    }
}
