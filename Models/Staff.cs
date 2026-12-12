using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSaleManagementSystem.Models
{
    public class Staff
    {
        public int StaffId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public int StoreId { get; set; }

        public int? ManagerId { get; set; }

        // Additional properties for displaying data
        public string StoreName { get; set; }

        public string ManagerName { get; set; }
    }
}
