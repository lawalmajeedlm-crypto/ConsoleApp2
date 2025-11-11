using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Class5
    {
        public static Char GetIndexOf(string str, int num)
        {
            if (num >= str.Length || num<0)
            {
                return 'A';
            }
            else
            {
                return str[num];
            }
        }
    }
}
