using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOsTele.Subscriber
{
    public class ChangePlanDto
    {
        public string PlanType { get; set; } = string.Empty;
        public decimal PlanFee { get; set; }
    }
}
