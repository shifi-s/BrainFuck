using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrainFuck
{
    public class Code
    {
        public List<ICommand> Commands { get; set; } = [];
        public void AddCommand(ICommand command)
        {
            Commands.Add(command);
        }
        public Code() { }
    }
}
