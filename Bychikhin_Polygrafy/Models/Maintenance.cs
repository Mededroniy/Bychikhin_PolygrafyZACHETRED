using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bychikhin_Polygrafy.Models
{
    public class Maintenance
    {
        public int MaintenanceID { get; set; }
        public string DeviceModel { get; set; }        
        public string EmployeeName { get; set; }      
        public DateTime MaintenanceDate { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }
        public string Description { get; set; }
        public decimal? Cost { get; set; }
        public string Status { get; set; }
    }
}
