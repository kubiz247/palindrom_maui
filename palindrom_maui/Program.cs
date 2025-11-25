using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace palindrom_maui
{
    internal class Program
    {
        static bool CzyPalindrom(string slowo)
        {
            if(string.IsNullOrEmpty(slowo))
                return false;

            slowo = slowo.ToLower();

            int i = 0;
            int j = slowo.Length - 1;

            while (i< j)
            {
                if (slowo[i] != slowo[j])
                    return false;
                i++;
                j--;
            }
            return true;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Podaj słowo: ");
            string wejscie = Console.ReadLine();

            bool wynik = CzyPalindrom(wejscie);

            if(wynik)
                Console.WriteLine("Słowo jest palindromem.");
            else
                Console.WriteLine("Słowo nie jest palindromem.");
        }
    }
}
