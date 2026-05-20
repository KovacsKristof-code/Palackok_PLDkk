using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Palackok_PLD
{
    internal class Palack
    {
        private string nev;
        private int maxUrtartalom;
        private int jelenlegiUrtartalom;

        public Palack(string nev, int maxUrtartalom)
        {
            this.nev = nev;
            this.maxUrtartalom = maxUrtartalom;
            this.jelenlegiUrtartalom = 1;
        }

        public Palack(string nev, int maxUrtartalom, int jelenlegiUrtartalom)
        {
            this.nev = nev;
            this.maxUrtartalom = maxUrtartalom;
            this.JelenlegiUrtartalom = jelenlegiUrtartalom;
        }

        public string Nev { get => nev; set => nev = value; }
        public int MaxUrtartalom { get => maxUrtartalom; set => maxUrtartalom = value; }
        public int JelenlegiUrtartalom
        {
            get => jelenlegiUrtartalom;
            set
            {
                if (value > this.maxUrtartalom)
                {
                    jelenlegiUrtartalom = this.maxUrtartalom;
                }
                else if (value == 0)
                {
                    jelenlegiUrtartalom = 0;
                    this.nev = null;
                }
                else
                {
                    jelenlegiUrtartalom = value;
                }
            }
        }

        public int suly()
        {
            return (int)(this.maxUrtartalom / 35 + this.jelenlegiUrtartalom);
        }

        public void HozzaOnt(Palack masikPalack)
        {
            if (this.nev == masikPalack.nev)
            {
                this.JelenlegiUrtartalom = masikPalack.jelenlegiUrtartalom;
                masikPalack.nev = null;
                masikPalack.jelenlegiUrtartalom = 0;
            }
            else if (this.nev != null)
            {
                this.JelenlegiUrtartalom = masikPalack.JelenlegiUrtartalom;
                string nevecske = this.nev.ToString();
                this.nev = $"Keverék ({nevecske} + {masikPalack.nev})";
                masikPalack.nev = null;
                masikPalack.jelenlegiUrtartalom = 0;
            }
        }

        public override bool Equals(object? obj)
        {
            Palack masikPalack = obj as Palack;
            if (this.nev == masikPalack.nev && this.maxUrtartalom == masikPalack.maxUrtartalom && this.jelenlegiUrtartalom == masikPalack.jelenlegiUrtartalom)
            {
                return true;
            }


            return false;
        }

        public override string ToString()
        {
            return $"{this.nev} maximum {this.MaxUrtartalom} ml, jelenleg: {this.jelenlegiUrtartalom}";
        }

    }
}