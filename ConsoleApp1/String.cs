using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class StringPrograms
    {

        public void ReverseOfString()
        {
            string str = "ajay";
            string RevStr = string.Empty;
            for (int i = str.Length ; i > 0; i--)
            {
                RevStr += str[i];
            }
            Console.WriteLine("Reversed String: " + RevStr);
            Console.ReadKey();
        }
        public void Palindrome()
        {
            string str = "nayan";
            string RevStr = string.Empty;
            string Temp = str.ToLower();
            for (int i = str.Length - 1; i >= 0; i--)
            {
                RevStr += str[i];
            }
            if(Temp == RevStr.ToLower())
            {
                Console.WriteLine("String is Palindrome");
            }
            else
            {
                Console.WriteLine("String is not Palindrome");
            }
            Console.ReadKey();
        }
        public void CountDuplicatechar()
        {
            string input = "programming";
            Dictionary<char, int> charcount = new Dictionary<char, int>();
            foreach (char ch in input)
            {
                if (charcount.ContainsKey(ch))
                {
                    charcount[ch]++;
                }
                else
                {
                    charcount[ch] = 1;
                }
            }
            foreach (var item in charcount)
            {
                if (item.Value > 1)
                {
                    Console.WriteLine(item.Key + " " + item.Value);
                }
            }
        }
        public void nonRepeating()
        {
            string input = "ajay";
            Dictionary<char, int> charcount = new Dictionary<char, int>();
            foreach (char ch in input)
            {
                if (charcount.ContainsKey(ch))
                {
                    charcount[ch]++;
                }
                else
                {
                    charcount[ch] = 1;
                }
            }
            foreach (char ch in input)
            {
                if (charcount[ch] == 1)
                {
                    Console.WriteLine("First non Repeating character is " + ch);
                    return;
                }
            }
        }
        public void CountVC()
        {
            string input = "Program";
            int vowelCount = 0, constantCount = 0;
            foreach (char ch in input.ToLower())
            {
                if (ch >= 'a' && ch <='z')
                {
                    if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
                    {
                        vowelCount++;
                    }
                    else if (char.IsLetter(ch))
                    {
                        constantCount++;
                    }
                }
            }
            Console.WriteLine("Vowel Count: " + vowelCount + " Constant count " +constantCount);
        }
        public void removeDuplicate()
        {
            string input = "rrrraaaaaajjjj";
            string result = string.Empty;
            //foreach (char ch in input)
            //{
            //    if (!result.Contains(ch))
            //    {
            //        result += ch;
            //    }
            //}
            //Console.WriteLine("String after removing duplicates: " + result);

            foreach (char ch in input)
            {
                bool isDuplicate = false;
                foreach (char r in result)
                {
                    if (ch == r)
                    {
                        isDuplicate = true;
                        break;
                    }
                }
                if (!isDuplicate)
                {
                    result += ch;
                }
            }
            Console.WriteLine("String after removing duplicates: " + result);
        }
    }
}
