using BrainFuck.Commands;
using System;
using System.Collections.Generic;

namespace BrainFuck
{
    public static class BracketsMatching
    {
        private static void Matchloops(List<ICommand> commands)
        {
            var stack = new Stack<int>();

            for (int i = 0; i < commands.Count; i++)
            {
                if (commands[i] is StartLoopCommand)
                    stack.Push(i);
                else if (commands[i] is EndLoopCommand end)
                {
                    int j = stack.Pop();
                    ((StartLoopCommand)commands[j]).MatchingIndex = i;
                    end.MatchingIndex = j;
                }
          
            }
        }
        private static void MatchConditions(List<ICommand> commands)
        {
            var stack = new Stack<int>();

            for (int i = 0; i < commands.Count; i++)
            {
                if (commands[i] is IfOpenCommand)
                    stack.Push(i);
                else if (commands[i] is ElseCommand)
                {
                    int j = stack.Pop();
                    ((IfOpenCommand)commands[j]).ElseOrEndIndex = i;
                    stack.Push(i);
                }
                else if (commands[i] is IfCloseCommand)
                {
                    int j = stack.Pop();
                    if (commands[j] is IfOpenCommand open)
                        open.ElseOrEndIndex = i;
                    else ((ElseCommand)commands[j]).EndIndex = i;   

                }

            }
        }
        public static void Match(List<ICommand> commands)
        {
            Matchloops(commands);
            MatchConditions(commands);
        }
    }

}
