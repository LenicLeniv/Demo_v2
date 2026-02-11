using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoExam_v1
{
    public class Order
    {
        public int Id { get; set; }
        public string Article { get; set; }
        public string DateOrder { get; set; }
        public string Status { get; set; }
        public string User { get; set; }
        public string Pickup { get; set; }
         public string DateDelivery { get; set; }
        public int Quantity { get; set; }
    }
}
