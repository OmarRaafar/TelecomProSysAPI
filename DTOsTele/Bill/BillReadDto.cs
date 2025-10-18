using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOsTele.Bill
{
    public class BillReadDto
    {
        public int Id { get; set; }
        public int SubscriberId { get; set; }
        public string SubscriberName { get; set; } = "";
        public string Month { get; set; } = "";
        public decimal PlanFee { get; set; }
        public decimal UsageCost { get; set; }
        public decimal RoamingCharges { get; set; }
        public decimal Discounts { get; set; }
        public decimal VAT { get; set; }
        public decimal FinalAmount { get; set; }
    }
}
