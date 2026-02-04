/*Here’s a quick but fun C# challenge for you, Vaughn:

🧩 Challenge
Problem:
Create a program that asks the user for a sentence and counts how many words are in it.*/

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordCounter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hi! What's your name?");
            string UserName = Console.ReadLine();
            Console.WriteLine($"Hello, {UserName}!\nI can count the words that you type under me. Try it!");
            string UserSentence = Console.ReadLine();
            char[] delimiters = new char[] { ' ', '\r', '\n', '\t' };
            int WordCount = UserSentence.Split(delimiters, StringSplitOptions.RemoveEmptyEntries).Length;
            Console.WriteLine($"You typed {WordCount} words!");
            Console.ReadKey();
            Console.WriteLine("Angas, no?");
        }
    }
}
