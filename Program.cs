using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act.List17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> allWords = new List<string>();

                Console.WriteLine("Enter 5 different sentences:");

                for (int i = 0; i < 5; i++)
                {
                    Console.Write($"\nSentence {i + 1}: ");
                    string sentence = Console.ReadLine().ToLower();
                    string[] words = sentence.Split(new char[] { ' ', '.', ',', '?', '!', ';', ':', '-', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (string word in words)
                    {
                        if (!allWords.Contains(word))
                        {
                            allWords.Add(word);
                        }
                    }
                }

                allWords.Sort(); 

                Console.WriteLine("\n Unique Word Analysis ");
                Console.WriteLine($"Total unique words: {allWords.Count}");
                Console.WriteLine("Words:");
                foreach (string word in allWords)
                {
                    Console.WriteLine(word);
                }
            
        }

    }
}

