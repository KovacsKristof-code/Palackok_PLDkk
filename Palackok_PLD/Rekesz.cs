using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Palackok_PLD
{
    internal class Rekesz
    {
        private int maxTeherbiras;
        private List<Palack> palackok;

        public Rekesz(int max)
        {
            this.maxTeherbiras = max;
            this.palackok = new List<Palack>();
        }

        public void HozzaAd(Palack p)
        {
            if (this.suly() + p.suly() <= maxTeherbiras)
            {
                palackok.Add(p);
            }
        }
        public bool Ures
        { get { return this.palackok.Count == 0; } }
        public int suly()
        {
            if (this.Ures)
            {
                return 0;
            }
            return palackok.Sum(x => x.suly());

        }

        public int betetDij()
        {
            int ossz = 0;
            foreach (var item in this.palackok)
            {
                if (item.GetType() == typeof(VisszavalthatoPalack))
                {
                    ossz += ((VisszavalthatoPalack)item).VisszavaltasiDij;

                }

            }

            return ossz;
        }

        public override string ToString()
        {
            string s = "";
            foreach (var item in this.palackok)
            {
                s += item + "\n";
            }

            s += $"A rekesz súlya: {this.suly()}\n";
            return s;
        }
    }
}