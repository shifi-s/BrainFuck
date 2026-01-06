using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrainFuck
{
    public interface  ICommand
    {
        public char Name { get; set; }
        public void Execute(Context context);  
    }
}
