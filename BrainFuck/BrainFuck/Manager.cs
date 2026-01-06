using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrainFuck
{
    public class Manager(string[] args)
    {
        private readonly string[] args = args;
        private bool debug = false;
        private string filePath="",input="";

        public void TryManage()
        {
            try
            {
                Manage();
            }
            catch (Exception e)
            {
                Console.WriteLine("ERROR: " + e.Message + e.StackTrace);
            }
        }
        private void Manage()
        {
            ManageArgs();   
            input = CodeReader.ReadCode(filePath!);
            Validation.IsValid(input);
            Code code = Parser.Parse(input);
            IInterpretor i = debug ? new DebuggInterpretor(code) : new Interpretor(code);
            i.Run();
        }
        private void ManageArgs()
        {
            if (args.Length == 0)
                throw new ArgumentException("filePath or filename required");
            if (args[0].StartsWith('-'))
                if (args[0] == "-d" || args[0] == "-debug")
                {
                    debug = true;
                    if (args.Length <= 1)
                        throw new ArgumentException("filePath or filename required");
                    filePath = args[1];
                }
                else throw new ArgumentException("unknown command");
            else filePath = args[0];
        }
    }
}
