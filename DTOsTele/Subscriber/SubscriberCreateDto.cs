using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOsTele.Subscriber
{
    public class SubscriberCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string PlanType { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public bool IsRoaming { get; set; }
        public decimal PlanFee { get; set; }
    }
}
