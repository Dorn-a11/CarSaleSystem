using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSaleManagementSystem.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }

        public int? VehicleId { get; set; }

        public int Quantity { get; set; } = 1;

        public decimal ListPrice { get; set; }

        public decimal Discount { get; set; } = 0;

        // Additional display properties
        public string VIN { get; set; }

        public string ProductName { get; set; }

        public decimal Subtotal
        {
            get
            {
                return Quantity * (ListPrice - Discount);
            }
        }
    }
}
