using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Palindrome_In_C_
{
    internal class Program
    {

        static int ReadNumber()
        {
            int Number = 0;

            Console.Write("Please, enter a number: ");
            Number = Convert.ToInt32(Console.ReadLine());
            //Number = int.Parse(Console.ReadLine());

            return Number;
        }

        // Using while loop
        static bool isPalindrome_01(int Number)
        {

            int rem = 0;
            int temp = Number;

            while (temp != 0)
            {
                rem = (rem * 10) + temp % 10;
                temp /= 10;
            }

            return (rem == Number) ? true : false;

        }
        // Using for loop
        static bool isPalindrome_02(int Number)
        {
            int rem = 0;

            for (int i = Number; i != 0; i /= 10)
            {
                rem = (rem * 10) + i % 10;
            }

            return (rem == Number) ? true : false;

        }

        static void Main(string[] args)
        {


            int Number = ReadNumber();

            if (isPalindrome_01(Number))
            {
                Console.WriteLine("Yes, it is palindrome!\n");
            }

            else
            {
                Console.WriteLine("No, it is not palindrome!\n");
            }


            // We can Use this also but using the if statement is much better and cleaner.
            //Console.WriteLine(isPalindrome_01(ReadNumber()) ? "\nPalindrome" : "\nNot Palindrome");

            Console.ReadKey();

        }

    }
}
