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
            string str = "this is a  test";
            string RevStr = string.Empty;
            for (int i = str.Length - 1; i >= 0; i--)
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
            if (Temp == RevStr.ToLower())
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
                if (ch >= 'a' && ch <= 'z')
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
            Console.WriteLine("Vowel Count: " + vowelCount + " Constant count " + constantCount);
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
        public void RevofSen()
        {
            string str = "My name is ajay";
            string[] words = str.Split(' ');
            string result = words[0] + " ";

            for (int w = 1; w < words.Length; w++)
            {
                string reversedWord = string.Empty;
                for (int i = words[w].Length - 1; i >= 0; i--)
                {
                    reversedWord += words[w][i];
                }
                result += reversedWord + " ";
            }

            result = result.Trim();
            Console.WriteLine(result);
            Console.ReadKey();
        }
        public void Primeno(int i)
        {
            bool isPrime = true;
            if (i <= 1)
            {
                isPrime = false;
            }
            else
            {
                for (int j = 2; j <= i / 2; j++)
                {
                    if (i % j == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
            }
            if (isPrime == true)
                Console.Write("Given no is prime " + i);
            else
                Console.Write("Given no not is prime " + i);
        }
        public void Fact(int i)
        {
            int fact = 1;
            for (int j = 1; j <= i; j++)
            {
                fact *= j;
            }
            Console.Write(fact);
        }
    }
}
