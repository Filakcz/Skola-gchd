using System.Text;
using System.Globalization;

namespace Letiste;

class Program
{
    static void Main(string[] args)
    {
        string path = "VstupniSoubory";

        string pathOut = "OutFolder";

        if (!Directory.Exists(pathOut))
        {
            Directory.CreateDirectory(pathOut);
        }

        if (Directory.Exists(path))
        {
            var files = Directory.GetFiles(path);
            Array.Sort(files);
            for (int i = 0; i < files.Count(); i++)
            {
                using (StreamWriter sw = new StreamWriter($"{pathOut}/out{i + 1}.txt"))
                {
                    sw.Write($"{Dijsktra(files[i])}");
                }
            }
        }
    }

    static string Dijsktra(string soubor)
    {
        List<Letiste> listLetiste = new List<Letiste>();

        int pocet;
        double vzdalenostDoletu;
        int start;
        int konec;

        try
        {
        using (StreamReader sr = new StreamReader(soubor))
        {
            pocet = Convert.ToInt32(sr.ReadLine());
            for (int i = 0; i < pocet; i++)
            {
                // na mym pc se 3,5 cetlo jako 35
                // proto convert vse na tecky a pouziti CultureInfo.InvariantCulture
                string[] line = sr.ReadLine()!.Trim().Replace(",", ".").Split();
                double x = double.Parse(line[0], CultureInfo.InvariantCulture); 
                double y = double.Parse(line[1], CultureInfo.InvariantCulture);

                listLetiste.Add(new Letiste(x,y));
            }

            string text = sr.ReadLine()!.Trim().Replace(",", ".");
            vzdalenostDoletu = double.Parse(text, CultureInfo.InvariantCulture);

            start = Convert.ToInt32(sr.ReadLine()!.Trim());
            konec = Convert.ToInt32(sr.ReadLine()!.Trim());
        }
        }
        catch
        {
            return "Chybne zadani";
        }

        // Console.WriteLine(vzdalenostDoletu);
        
        for (int i = 0; i < listLetiste.Count() - 1; i++)
        {
            for (int j = i + 1; j < listLetiste.Count(); j++)
            {
                double distLetiste = VzdalenostMeziLetisti(listLetiste[i], listLetiste[j]);
                if (distLetiste <= vzdalenostDoletu)
                {
                    listLetiste[i].Hrany.Add(new Hrana(j, distLetiste));
                    listLetiste[j].Hrany.Add(new Hrana(i, distLetiste));
                }
            }
        }

        PriorityQueue<int, double> queue = new PriorityQueue<int, double>();

        int[] predchoziLetiste = new int[pocet];
        predchoziLetiste[start] = -1;

        double[] vzdalenosti = new double[pocet];
        Array.Fill(vzdalenosti, double.MaxValue);
        vzdalenosti[start] = 0;

        queue.Enqueue(start, 0);

        while (queue.Count > 0)
        {
            int aktualni = queue.Dequeue();

            foreach (Hrana hrana in listLetiste[aktualni].Hrany)
            {
                double novaVzdalenost = hrana.Vzdalenost + vzdalenosti[aktualni];
                if (novaVzdalenost < vzdalenosti[hrana.Kam])
                {
                    vzdalenosti[hrana.Kam] = novaVzdalenost;
                    predchoziLetiste[hrana.Kam] = aktualni;
                    queue.Enqueue(hrana.Kam, novaVzdalenost);
                }
            }
            
        }

        if (vzdalenosti[konec] == double.MaxValue)
        {
            return "Cesta neexistuje";
        }


        List<int> vysledek = new List<int>();
        while (konec != start)
        {
            vysledek.Add(konec);
            konec = predchoziLetiste[konec];
        }
        vysledek.Add(konec);

        int pocetVysledek = vysledek.Count();
        StringBuilder sb = new StringBuilder();

        for (int i = (pocetVysledek - 1); i >= 0; i--)
        {
            sb.Append($"{vysledek[i]}");
            if (i > 0)
            {
                sb.Append(" ");
            }
        }

        return sb.ToString();
    }


    class Letiste
    {
        public double X {get; }
        public double Y {get; }
        public List<Hrana> Hrany {get; set;}

        public Letiste(double x, double y)
        {
            X = x;
            Y = y;
            Hrany = new List<Hrana>();
        }
    }

    record struct Hrana (int Kam, double Vzdalenost);
    
    static double VzdalenostMeziLetisti(Letiste letiste1, Letiste letiste2)
    {
        double dx = letiste1.X - letiste2.X;
        double dy = letiste1.Y - letiste2.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}
