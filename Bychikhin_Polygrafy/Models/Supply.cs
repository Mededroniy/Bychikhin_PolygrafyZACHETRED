using System;

namespace Bychikhin_Polygrafy
{
    public class Supply
    {
        public int SupplyID { get; set; }
        public int DeviceID { get; set; }
        public string SupplyType { get; set; }
        public string Name { get; set; }
        public int CurrentLevel { get; set; }
        public int MinLevel { get; set; }
        public DateTime? LastReplacementDate { get; set; }
        public string DeviceModel { get; set; }
    }
}