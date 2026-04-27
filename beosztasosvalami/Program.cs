using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beosztasosvalami
{
    internal class Program
    {
        static List<Tanora> TanoraLista;
        static void F1_5()
        {
            Fajlkezelo.Kezelo();
            TanoraLista = Fajlkezelo.TanoraLista;
        }
        static void F2()
        {
            Console.WriteLine($"A fajlban {TanoraLista.Count} bejegyzes talalhato");
        }

        static void F3()
        {
            int orasum = 0;
            foreach (var tanora in TanoraLista)
            {
                orasum += tanora.Oraszam;
            }
            Console.WriteLine($"Az iskolaban {orasum} ora van megtartva egy heten");
        }

        static void F4()
        {
            Console.WriteLine();
            Console.WriteLine("lekerdezett tanar neve(exact name, case sensitive input)= ");
            string lekerdezettanar = Console.ReadLine();
            int tanarorasum = 0;
            foreach(var tanora in TanoraLista)
            {
                if (tanora.Tanar == lekerdezettanar)
                {
                    tanarorasum += tanora.Oraszam;
                }
            }
            Console.WriteLine($"A(z) {lekerdezettanar} nevu tanarnak {tanarorasum} oraja van egy heten");
        }

        static void F6()
        {
            Console.WriteLine();
            Console.WriteLine("osztaly= ");
            string lekerdezettosztaly = Console.ReadLine();
            Console.WriteLine();
            Console.WriteLine("tantargy= ");
            string lekerdezetttantargy = Console.ReadLine();
            int tempnum = 0;
            foreach (var tanora in TanoraLista)
            {
                if (tanora.Osztaly == lekerdezettosztaly && tanora.Tantargy == lekerdezetttantargy)
                {
                    tempnum += 1;
                }
            }
            if (tempnum == 1)
            {
                Console.WriteLine("nem tanuljak csoportbontasban");
            }
            else if (tempnum == 0) { Console.WriteLine("nincs ilyen kombinacio"); }
            else if (tempnum < 0) { Console.WriteLine("grat valahogy sikerult negativ orat tartanod, ide nem lett volna szabad eljutnod de valahogy sikerult nagyon ugyes vagy szivbol gratulalok"); }
            else { Console.WriteLine("csoportbontasban tanuljak"); } 
        }
        static void F7()
        {
            HashSet<string> tanarok = new HashSet<string>();
            foreach(var tanora in TanoraLista)
            {
                tanarok.Add(tanora.Tanar);
            }
            Console.WriteLine($"az iskolaban {tanarok.Count} tanar tanit");
        }
        static void Main(string[] args)
        {
            F1_5();
            F2();
            F3();
            F4();
            F6();
            F7();
        }
    }
}
