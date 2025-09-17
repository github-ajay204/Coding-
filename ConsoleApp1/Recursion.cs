using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{

    //    Print array elements using recursion
    //Reverse a string recursively
    //Check if string is palindrome
    //Maximum/Minimum element in array recursively
    public class Recursion
    {
        public void RevofNo()
        {
            int No = 123456;
            int RevNo = 0;
            while (No > 0)
            {
                int rem = No % 10;
                RevNo = (RevNo * 10) + rem;
                No = No / 10;
            }
            Console.WriteLine("Reversed Number: " + RevNo);
            Console.ReadKey();
        }
        public void RecPrintArra(int[] arr, int i)
        {
            if (arr.Length == i) { return; }
            Console.Write(arr[i] + " ");
            RecPrintArra(arr, i + 1);
        }
        public string Revofstring(string str)
        {
            if (str.Length <= 1) { return str; }
            return str[str.Length - 1] + Revofstring(str.Substring(0, str.Length - 1));
        }
        public bool Palindrome(string str, int start, int end)
        {
            if (start >= end) { return true; }
            if (str[start] != str[end]) { return false; }

            return Palindrome(str, start + 1, end - 1);
        }
    }
}
