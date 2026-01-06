using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrainFuck.Commands
{
    public class ElseCommand : ICommand
    {
        public int EndIndex {  get; set; }
        public char Name { get; set; }
        public void Execute(Context context)
        {
            context.Pc = EndIndex + 1;
        }
    }
}
