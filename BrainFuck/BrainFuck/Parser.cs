using BrainFuck.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrainFuck
{
    public class Parser
    {
        public Parser() { }
        public static Code Parse(string input)
        {
            Code code = new();
            foreach (var c in input)
            {
                switch (c)
                {
                    case '+': code.AddCommand(new IncrementCommand { Name=c}); break;
                    case '-': code.AddCommand(new DecrementComand { Name = c }); break;
                    case '>': code.AddCommand(new MoveRightCommand { Name = c }); break;
                    case '<': code.AddCommand(new MoveLeftCommand { Name = c }); break;
                    case '.': code.AddCommand(new OutputCommand { Name = c }); break;
                    case ',': code.AddCommand(new InputCommand { Name = c }); break;
                    case '[': code.AddCommand(new StartLoopCommand { Name = c }); break;
                    case ']': code.AddCommand(new EndLoopCommand { Name = c }); break;
                    case '{': code.AddCommand(new IfOpenCommand { Name = c }); break;
                    case ':': code.AddCommand(new ElseCommand { Name = c }); break;
                    case '}': code.AddCommand(new IfCloseCommand { Name = c }); break;
                    case '^': code.AddCommand(new PowCommand { Name = c }); break;
                    default:
                        break;
                }

            }
            BracketsMatching.Match(code.Commands);
            return code;
        }
    }
}
