using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstApp
{
    internal class Order
    {
        public int id {  get; set; }
        public string date { get; set; }
        public string address { get; set; }
        public string phoneNumber { get; set; }
        public int user_id { get; set; }
        public string info { get; set; }

        public Order() { }

        public Order(string date, string address, string phoneNumber, int user_id, string info)
        {
            this.date = date;
            this.info = info;
            this.address = address;
            this.phoneNumber = phoneNumber;
            this.user_id = user_id; 
        }
    }
}
