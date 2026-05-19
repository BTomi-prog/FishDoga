using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FishDoga
{
    internal class ServerConnection
    {
        HttpClient client = new HttpClient();
        public ServerConnection(string url)
        {
            client.BaseAddress = new Uri(url);
        }

        public async Task<List<Fish>> GetFish()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("/fish");
                string res = await response.Content.ReadAsStringAsync();
                Console.WriteLine(res);
                response.EnsureSuccessStatusCode();
                List<Fish> lista = JsonSerializer.Deserialize<List<Fish>>(res);
                return lista;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
                return null;
            }
            
        }

        public async Task<bool> PostFish(string Type, int Weight)
        {
            try
            {
                Fish newFish = new Fish(Type, Weight);
                string jsonD = JsonSerializer.Serialize(newFish);
                StringContent content = new StringContent(jsonD, Encoding.UTF8, "Application/JSON");
                HttpResponseMessage response = await client.PostAsync("/fish", content);
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
                return false;
            }

            
        }
    }
}
