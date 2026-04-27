namespace tantargyfelosztas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Ora> orak = new List<Ora>();

            using (StreamReader sr = new StreamReader("beosztas.txt"))
            {
                while (!sr.EndOfStream)
                {
                    Ora o = new Ora();
                    o.Tanar = sr.ReadLine();
                    o.Tantargy = sr.ReadLine();
                    o.Osztaly = sr.ReadLine();
                    o.Oraszam = int.Parse(sr.ReadLine());

                    orak.Add(o);
                }
            }

            Console.WriteLine($"2. feladat\nA fájlban {orak.Count} bejegyzés van.");

            int ossz = orak.Sum(o => o.Oraszam);

            Console.WriteLine("3. feladat");
            Console.WriteLine($"Az iskolában a heti összóraszám: {ossz}");

            Console.Write("4. feladat\nEgy tanár neve= ");
            string nev = Console.ReadLine();

            int ora = orak
                .Where(o => o.Tanar == nev)
                .Sum(o => o.Oraszam);

            Console.WriteLine($"A tanár heti óraszáma: {ora}");

            var osztalyfonokok = orak
                .Where(o => o.Tantargy == "osztalyfonoki")
                .Select(o => $"{o.Osztaly} - {o.Tanar}");

            File.WriteAllLines("of.txt", osztalyfonokok);

            Console.Write("6. feladat\nOsztály= ");
            string osztaly = Console.ReadLine();

            Console.Write("Tantárgy= ");
            string tantargy = Console.ReadLine();

            int db = orak.Count(o => o.Osztaly == osztaly && o.Tantargy == tantargy);

            if (db > 1)
                Console.WriteLine("Csoportbontásban tanulják.");
            else
                Console.WriteLine("Osztályszinten tanulják.");

            int tanarDb = orak
                .Select(o => o.Tanar)
                .Distinct()
                .Count();

            Console.WriteLine("7. feladat");
            Console.WriteLine($"Az iskolában {tanarDb} tanár tanít.");
        }
    }
}
