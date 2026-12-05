using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSaleManagementSystem.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public bool OrderStatus { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public int StaffId { get; set; }
        public string StaffName { get;set; }
        public int StoreId { get;set;}
        public string StoreName { get; set; }

    }
}
