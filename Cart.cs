using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstApp
{
    public class Cart
    {
        public int id { get; set; }
        public int userid { get; set; }
        public string Name { get; set; }

        public Cart()
        {
            
        }

        public Cart(int id, string name)
        {
            userid = id;
            Name = name;
        }
    }
}
