using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrainFuck
{
    public class Memory
    {
        public  List<byte> Cells { get; } 
        public int Pointer { get; private set; }

        public Memory()
        {
            Cells = [0]; 
            Pointer = 0;
        }

        public void MoveRight()
        {
            Pointer++;
            if (Pointer >= Cells.Count)
            {
                Cells.Add(0); 
            }
        }

        public void MoveLeft()
        {
            if (Pointer > 0)
                Pointer--;
            else
                Cells.Insert(0, 0);
                
        }

        public byte GetValue() => Cells[Pointer];
        public void SetValue(byte value) => Cells[Pointer] = value;

    }
}
