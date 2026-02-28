using System;
namespace Amaliy4
{
    class Dastur
    {
        static void Main()
        {
            //Katta harf
            Console.Write("Kirish: ");
            char belgi = char.Parse(Console.ReadLine());
            bool harf = (belgi >= 'A' && belgi <= 'Z');
            if (harf)
            {
               Console.WriteLine("Ha");
            }
            else
            {
                Console.WriteLine("Yo'q");
            }

            //Ha/yoʻq javobini berish (Bool)
            Console.Write("Dasturlash yoqadimi?: ");
            char yoqadimi = char.Parse(Console.ReadLine().ToLower());
            if (yoqadimi == 'h')
            {
                Console.WriteLine("Ajoyib!");
            }
            else if (yoqadimi == 'y')
            {
                Console.WriteLine("Afsus!");
            }
            else
            {
                Console.WriteLine("xato tanlov kiritildi");
            }

            //Ismdagi birinchi harf
            Console.Write("ismingizni kiriting: ");
            string ism = Console.ReadLine();
            char birinchiHarf = ism[0];
            Console.WriteLine($"ismingizni birinchi harfi-{birinchiHarf}: {ism}");
        }
    }
}