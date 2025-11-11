using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Class10
    {
        public static int breakOfNum(int num)
        {
            int result = 0;
            for (int i = 10; i <num; i++)
            {
                if (i == 4)
                {
                    break;
                }
            }
            return result;
        }   
    }
}
