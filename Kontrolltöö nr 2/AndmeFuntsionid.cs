using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kontrolltöö_nr_2
{
    public class AndmeFuntsionid
    {
        public static void KirjutaLogi(string teade)
        {
            using (StreamWriter sw = new StreamWriter("logi.txt", true))
            {
                string aeg = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
                sw.WriteLine($"[{aeg}] - {teade}");
            }
        }

        public static void RiigiOtsing()
        {
            Dictionary<string, string> riigid = new Dictionary<string, string>()
        {
            {"EE", "Eesti"},
            {"FI", "Soome"},
            {"DE", "Saksamaa" }
        };

            Console.Write("Sisesta riigi kood: ");
            string kood = Console.ReadLine().ToUpper();

            if (riigid.ContainsKey(kood))
            {
                Console.WriteLine("Riik: " + riigid[kood]);
            }
            else
            {
                Console.Write("Riiki ei leitud. Sisesta riigi nimi: ");
                string nimi = Console.ReadLine();
                riigid.Add(kood, nimi);
            }
            

            Console.WriteLine("\nKõik riigid:");
            foreach (KeyValuePair<string, string> paar in riigid)
            {
                Console.WriteLine(paar.Key + " - " + paar.Value);
            }

        }

        public static Tuple<int, double> LoeJaArvuta()
        {
            try
            {
                string tekst = File.ReadAllText("arvud.txt");
                string[] osad = tekst.Split(',');

                int summa = 0;

                foreach (string s in osad)
                {
                    int arv = int.Parse(s.Trim());
                    summa += arv;
                }

                double keskmine = (double)summa / osad.Length;

                return new Tuple<int, double>(summa, keskmine);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Viga: " + ex.Message);
                return new Tuple<int, double>(0, 0);
            }
        }

        public static void HaldaAutosid()
        {
            List<Auto> autod = new List<Auto>()
        {
            new Auto("Toyota", 5.5, 40),
            new Auto("BMW", 8.0, 15),
            new Auto("Audi", 6.5, 8)
        };

            
            Auto parim = autod[0];

            foreach (Auto auto in autod)
            {
                if (auto.ArvutaSoiduulatus() > parim.ArvutaSoiduulatus())
                {
                    parim = auto;
                }
            }

            Console.WriteLine("Suurima sõiduulatusega auto: " + parim.Mudel);

          
            Console.WriteLine("Autod, mis vajavad tankimist:");
            foreach (Auto auto in autod)
            {
                if (auto.PaagisOnKutust < 10)
                {
                    Console.WriteLine(auto.Mudel);
                }
            }

         
            using (StreamWriter sw = new StreamWriter("autod.txt"))
            {
                foreach (Auto auto in autod)
                {
                    sw.WriteLine($"{auto.Mudel},{auto.KutuseKulu},{auto.PaagisOnKutust}");
                }
            }
        }
    }
}
