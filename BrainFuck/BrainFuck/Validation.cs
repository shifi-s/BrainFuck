using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrainFuck
{
    public class Validation
    {

        public Validation()
        {

        }
        public static void IsValid(string input)
        {
            int count = 0;
            foreach (var sign in input)
            {
                if (sign == '[')
                    count++;
                else if (sign == ']')
                    count--;
                if (count < 0)
                    throw new InvalidOperationException("invalid code");
            }
            if (count != 0)
                throw new InvalidOperationException("invalid code");
        }
    }
}
