using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Palackok_PLD
{
    internal class VisszavalthatoPalack : Palack
    {
        private int visszavaltasiDij;

        public VisszavalthatoPalack(string nev, int maxUrtartalom, int jelenlegiUrtartalom = 1, int visszavaltasiDij = 25) : base(nev, maxUrtartalom, jelenlegiUrtartalom)
        {
            this.visszavaltasiDij = visszavaltasiDij;
        }

        public int VisszavaltasiDij { get => visszavaltasiDij; set => visszavaltasiDij = value; }

        public override string ToString()
        {
            return "Viszaváltható palack: " + base.ToString() + $" {this.VisszavaltasiDij} Ft";
        }
    }
}