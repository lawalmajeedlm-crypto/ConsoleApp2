using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Class4
    {
        public static string ToCaseOf(string str)
        {
            string result = str.ToUpper(new CultureInfo("tr-TR", false));
            { return result; }
        }
    }
}
