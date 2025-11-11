using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Class6
    {
        public static bool ToCompareOF(string str)
        {
            bool result;
            if( result = str.Contains("ice cream"))
            {
                return result;
            }
            else if (result = str.Contains("chocolate")) 
            {
                return result;
            }
            else
            {
                return false;
            }
        }
    }
}

