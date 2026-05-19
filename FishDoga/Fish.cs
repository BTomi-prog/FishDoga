using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FishDoga
{
    internal class Fish
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public int Weight { get; set; }

        public Fish( string type, int weight)
        {
            
            this.Type = type;
            this.Weight = weight;
        }
        public override string ToString() 
        {
            return $"Type: {Type}, Waight: {Weight}";
        }
    }
}
