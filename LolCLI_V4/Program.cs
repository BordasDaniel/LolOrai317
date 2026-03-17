namespace LolCLI_V4
{
    public class Program
    {

        public static List<Hos> hosokList = [];

        public static void Beolvas()
        {
            string fajlnev = "champions2017_V4.txt";
            try
            {
                using (StreamReader sr = new StreamReader(fajlnev))
                {
                    sr.ReadLine(); // fejléc átugrása

                    while (!sr.EndOfStream)
                    {
                        hosokList.Add(new Hos(sr.ReadLine()));
                    }
                    Console.WriteLine("Sikeres beolvasás!");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Sikertelen beolvasás: {ex.Message}");
            }
        }

            static void Feladat3()
            {
                Hos? keresettHos = null;
                do
                {
                    string hosNeve = Console.ReadLine();
                    keresettHos = hosokList.FirstOrDefault(h => h.Name == hosNeve);
                    if (keresettHos == null) Console.WriteLine("Nincs ilyen hős, próbáld újra!");


                } while(keresettHos == null);

                Console.WriteLine($"{keresettHos.Name} adatai: HP:{keresettHos.HP};Sebzés: {keresettHos.AttackDamage}");

            }

            static void Feladat5()
            {
                Hos minimumAd = hosokList[0];

                for (int i = 1; i< hosokList.Count; i++)
                {
                    if (hosokList[i].ADLevel(5) < minimumAd.ADLevel(5))
                    {
                        minimumAd = hosokList[i];
                    }
                }

                Console.WriteLine($"5. szinten a legkisebb sebzéssel rendelkező hős: {minimumAd.Name}; sebzés={minimumAd.AttackDamage}");
            }


            static void Main(string[] args)
            {
                Beolvas();
                Feladat3();
                Feladat5();
                Console.ReadKey();
            }
        }
    }
