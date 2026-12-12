using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSaleManagementSystem.Models
{
    public class Vehicle
    {
        public int VehicleId { get; set; }

        public int ProductId { get; set; }

        public int SupplierId { get; set; }

        public int StoreId { get; set; }

        public string VIN { get; set; }

        public string EngineNumber { get; set; }

        public string Color { get; set; }

        public decimal PurchasePrice { get; set; }

        public string VehicleStatus { get; set; }

        // Additional properties for DataGridView
        public string ProductName { get; set; }

        public string SupplierName { get; set; }

        public string StoreName { get; set; }
    }
}
