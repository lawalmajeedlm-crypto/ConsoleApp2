using System;
using System.Linq;
public class Kata
{
    public static bool IsAnagram(string a, string b)
    {
        a = a.ToLower();
        b = b.ToLower();
        if (a.Length != b.Length)
            return false;
        char[] arr1 = a.ToCharArray();
        char[] arr2 = b.ToCharArray();
        Array.Sort(arr1);
        Array.Sort(arr2);
        string sorted1 = new string(arr1);
        string sorted2 = new string(arr2);
        if (sorted1 == sorted2)
        {
            return true;
        }
        else return false;
    }
}