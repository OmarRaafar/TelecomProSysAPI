using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelTele
{
    public class Bill
    {
        public int Id { get; set; }

        public int SubscriberId { get; set; }
        public Subscriber Subscriber { get; set; } = null!;

        public string Month { get; set; } = string.Empty; 
        public decimal? PlanFee { get; set; }
        public decimal? UsageCost { get; set; }
        public decimal RoamingCharges { get; set; }
        public decimal Discounts { get; set; }
        public decimal VAT { get; set; }
        public decimal FinalAmount { get; set; }
    }

}
