using System;

namespace Bychikhin_Polygrafy
{
    public class Device
    {
        public int DeviceID { get; set; }
        public string ModelName { get; set; }
        public string TypeName { get; set; }
        public string ManufacturerName { get; set; }
        public string SerialNumber { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string Status { get; set; }
        public string Location { get; set; }
        public string MaxResolution { get; set; }
        public int? PrintSpeed { get; set; }
        public decimal? Cost { get; set; }
    }
}
