using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace beosztasosvalami
{
    internal class Fajlkezelo
    {
        public static List<Tanora> TanoraLista = new List<Tanora> { };
        static string fajlnev = "beosztas.txt";

        public static void Kezelo()
        {
            using (StreamReader sr = new StreamReader(fajlnev))
            {
                while (!sr.EndOfStream)
                {
                    string tanartemp = sr.ReadLine();
                    string tantargytemp = sr.ReadLine();
                    string osztalytemp = sr.ReadLine();
                    int oraszamtemp = Int32.Parse(sr.ReadLine());
                    Tanora tanoratemp = new Tanora(tanartemp, tantargytemp, osztalytemp, oraszamtemp);
                    TanoraLista.Add(tanoratemp);
                }
            }

            using (StreamWriter sw = new StreamWriter("of.txt"))
            {
                foreach (var tanora in TanoraLista)
                {
                    if (tanora.Tantargy == "osztalyfonoki")
                    {
                        sw.WriteLine($"{tanora.Osztaly} - {tanora.Tanar}");
                    }
                }
            }
        }
    }
}