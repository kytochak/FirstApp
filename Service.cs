using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstApp
{
    class Service
    {
        public int id { get; set; }
        public string date { get; set; }
        public string name { get; set; }
        public int userId { get; set; }

        public Service()
        {
            
        }

        public Service(string date, string name, int id)
        {
            this.date = date;
            this.name = name;
            userId = id;
        }
    }
}
