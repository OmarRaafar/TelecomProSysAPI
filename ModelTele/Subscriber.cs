using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelTele
{
    public class Subscriber
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; } = string.Empty;
        public string PlanType { get; set; } = "Basic"; 
        public string Country { get; set; } = "Egypt";
        public bool IsRoaming { get; set; } = false;
        public bool Active { get; set; } = true;
        public DateTime ActivatedAt { get; set; } = DateTime.Now;
        public decimal PlanFee { get; set; } = 30.0m;

        public ICollection<UsageRecord> UsageRecords { get; set; } = new List<UsageRecord>();
        public ICollection<Bill> Bills { get; set; } = new List<Bill>();
    }

}
