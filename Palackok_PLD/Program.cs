using System.Runtime.CompilerServices;

namespace Palackok_PLD
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Palack p = new Palack("Narancslé", 500);
            Palack p1 = new Palack("Baracklé", 500, 100);
            Palack p2 = new Palack("Baracklé", 500, 0);
            List<Palack> palackok = new List<Palack>() { p, p1, p2 };

            foreach (Palack palack in palackok)
            {
                Console.WriteLine(palack);
            }
            Console.WriteLine($"{p.Nev} és {p1.Nev} palackok {(p.Equals(p1) ? "Egyformák" : "Nem egyformák")}");
            p.HozzaOnt(p1);
            foreach (Palack palack in palackok)
            {
                Console.WriteLine(palack);
            }


            Rekesz rekesz = new Rekesz(100000);
            rekesz.HozzaAd(p);
            rekesz.HozzaAd(p1);
            rekesz.HozzaAd(p2);
            rekesz.HozzaAd(new VisszavalthatoPalack("Pepsi", 1000, 800, 50));
            rekesz.HozzaAd(new VisszavalthatoPalack("Mandarin", 500, 800, 50));
            Console.WriteLine("----------------Rekesz: ---------------");
            Console.WriteLine(rekesz);

            Console.WriteLine($"A betétdij összesen: {rekesz.betetDij()}");

        }
    }
}