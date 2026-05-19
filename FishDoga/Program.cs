using System.ComponentModel;
using System.Threading.Tasks;

namespace FishDoga
{
    internal class Program
    {
        static ServerConnection conn = new ServerConnection("http://localhost:3000");
        static List<Fish> lista = new List<Fish>();
        static async Task Main(string[] args)
        {
            lista = await conn.GetFish();
            //await CreateFish();
            Console.WriteLine($"összes hal súlya egyben: {lista.Sum(x => x.Weight)}");
        }

        private static async Task CreateFish()
        {
            Console.WriteLine("Add meg a hal tipusát");
            string tipus = Console.ReadLine();
            Console.WriteLine("Add meg a hal súlyát");
            string suly = Console.ReadLine();
            int weight;
            if (int.TryParse(tipus, out weight))
            {
                Console.WriteLine("A szám csak egész szám lehet");
            }

            bool succes = await conn.PostFish(tipus, int.Parse(suly));
            if (succes)
            {
                Console.WriteLine("sikeres létrehozás");
            }
            else
            {
                Console.WriteLine("nem sikerült");
            }
        }
    }
}
