using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Practice
    {
        public void countVowelConst(string str)
        {
            int VoewlCount = 0, Consonent = 0;
            foreach (char ch in str.ToLower())
            {
                if (ch >= 'a' && ch <= 'z')
                {
                    if (ch == 'a' || ch == 'e')
                    {
                        VoewlCount++;
                    }
                    else
                    {
                        Consonent++;
                    }
                }
            }
            Console.WriteLine("Vowel count " + VoewlCount + "Consonent count " + Consonent);
        }
    }
}
