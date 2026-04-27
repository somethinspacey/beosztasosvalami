using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beosztasosvalami
{
    internal class Tanora
    {
        private string tanar;
        private string tantargy;
        private string osztaly;
        private int oraszam;

        public string Tanar { get => tanar; set => tanar = value; }
        public string Tantargy { get => tantargy; set => tantargy = value; }
        public string Osztaly { get => osztaly; set => osztaly = value; }
        public int Oraszam { get => oraszam; set => oraszam = value; }

        public Tanora(string tanar, string tantargy, string osztaly, int oraszam)
        {
            this.tanar = tanar;
            this.tantargy = tantargy;
            this.osztaly = osztaly;
            this.oraszam = oraszam;
        }
    }
}
