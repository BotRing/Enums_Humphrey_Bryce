using System;

namespace Enums_Humphrey_Bryce
{
    enum Months     // Different month number options
    {
        Jan = 1,
        Feb,
        Mar,
        Apr,
        May,
        Jun,
        Jul,
        Aug,
        Sep,
        Oct,
        Nov,
        Dec
    }


    class Program
    {
        static void Main(string[] args)
        {
            int myBirthMonth = (int)Months.Aug;     // My birth month
            int myBirthDay = 14;                    // My birth day
            int myBirthYear = 2007;                 // My birth year

            string myBirthDate = $"My birthday is on {myBirthMonth}/{myBirthDay}/{myBirthYear}";    // text with my birthday all togethor

            File.WriteAllText("myFile.txt", "This is my text file!\n");     // Origonal file
            Console.WriteLine(File.ReadAllText("myFile.txt"));

            File.WriteAllText("myFile.txt", "WooHoo more text added to file!\n");   // File is modified 
            Console.WriteLine(File.ReadAllText("myFile.txt"));

            if (!File.Exists("newFile.txt"))
            {
                File.Copy("myFile.txt", "newFile.txt");
            }
            else
            {
                File.Replace("newFile.txt", "myFile.txt", "backupFile.txt");
            }

            File.AppendAllText("newFile.txt", myBirthDate);
            Console.WriteLine(File.ReadAllText("newFile.txt"));
        }
    }
}
