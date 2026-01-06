using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrainFuck
{
    public class Interpretor(Code code):IInterpretor
    {
        protected readonly Code code = code;
        protected readonly Context context = new();
        protected bool quit = false;
        protected virtual void BeforeStep(ICommand cmd) { }

        public  void Run()
        {
            while (context.Pc >= 0 && context.Pc < code.Commands.Count)
            {
                if (quit)
                {
                    return;  
                }
                
                var cmd = code.Commands[context.Pc];
                BeforeStep(cmd);
                cmd.Execute(context);
                
            }
        }
    }
}


