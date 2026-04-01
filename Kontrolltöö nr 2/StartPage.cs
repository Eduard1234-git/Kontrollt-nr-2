using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Kontrolltöö_nr_2
{
    internal class StartPage
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n--- MENÜÜ ---");
                Console.WriteLine("1 - Kirjuta Logi");
                Console.WriteLine("2 - Riigi otsing");
                Console.WriteLine("3 - Loe ja arvuta failist");
                Console.WriteLine("4 - Halda autosid");
                Console.WriteLine("0 - Välju");

                Console.Write("Valik: ");
                string valik = Console.ReadLine();

                switch (valik)
                {
                    case "1":
                        Console.Write("Sisesta teade: ");
                        string teade = Console.ReadLine();
                        AndmeFuntsionid.KirjutaLogi(teade);
                        break;

                    case "2":
                        AndmeFuntsionid.RiigiOtsing();
                        break;

                    case "3":
                        var tulemus = AndmeFuntsionid.LoeJaArvuta();
                        Console.WriteLine("Summa: " + tulemus.Item1);
                        Console.WriteLine("Keskmine: " + tulemus.Item2);
                        break;

                    case "4":
                        AndmeFuntsionid.HaldaAutosid();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Vale valik!");
                        break;
                }
            }
        }
    }
}
