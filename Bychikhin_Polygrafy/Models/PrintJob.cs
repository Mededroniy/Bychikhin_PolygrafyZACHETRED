using System;

namespace Bychikhin_Polygrafy
{
    public class PrintJob
    {
        public int JobID { get; set; }
        public int DeviceID { get; set; }
        public int EmployeeID { get; set; }
        public DateTime JobDate { get; set; }
        public int PagesCount { get; set; }
        public string JobType { get; set; }
        public string Status { get; set; }
        public string DeviceModel { get; set; }
        public string EmployeeName { get; set; }
    }
}