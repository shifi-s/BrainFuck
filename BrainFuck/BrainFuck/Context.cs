using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrainFuck
{
    public class Context
    {
        public Action<char> OutputChar { get; set; } = Console.Write;
        public Memory Memory {  get;private set; }
        public  int Pc { get; set; } 
        public Context()
        {
            Memory = new();
            Pc = 0;
        }
    }
}
