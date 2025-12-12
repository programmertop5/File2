using System;
using System.IO;
using System.Text;

namespace FileIO
{
    internal class Program
    {
        static void ModerateFile(string textPath, string wordsPath)
        {
            
            if (!File.Exists(textPath))
            {
                throw new FileNotFoundException("File not found", textPath);
            }
            if (!File.Exists(wordsPath))
            {
                throw new FileNotFoundException("File not found", wordsPath);
            }

            
            string text;
            using (FileStream fs = new FileStream(textPath, FileMode.Open))
            {
                using (StreamReader sr = new StreamReader(fs, Encoding.UTF8))
                {
                    text = sr.ReadToEnd();
                }
            }

            
            using (FileStream fs = new FileStream(wordsPath, FileMode.Open))
            {
                using (StreamReader sr = new StreamReader(fs, Encoding.UTF8))
                {
                    string word;
                    while ((word = sr.ReadLine()) != null)
                    {
                        string stars = new string('*', word.Length);
                        text = text.Replace(word, stars);
                    }
                }
            }

            
            using (FileStream fs = new FileStream(textPath, FileMode.Create))
            {
                using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
                {
                    sw.Write(text);
                }
            }

            Console.WriteLine("Result :");
            Console.WriteLine(text);

        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Enter the path to the text file: ");
            string textPath = Console.ReadLine();

            Console.Write("Enter the path to the file with the words to moderate: ");
            string wordsPath = Console.ReadLine();

            try
            {
                ModerateFile(textPath, wordsPath);
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine("Exception: {0}", ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: {0}", ex.Message);
            }
        }
    }
}
