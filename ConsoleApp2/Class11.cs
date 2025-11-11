using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Class11
    {
        public static string Splitof(string str)
        {
            string[] result = str.Split();
            return string.Join(":", result);
        }
    }
}
