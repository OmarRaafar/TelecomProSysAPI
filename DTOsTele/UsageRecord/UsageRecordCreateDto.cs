using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOsTele.UsageRecord
{
    public class UsageRecordCreateDto
    {
        public int SubscriberId { get; set; }
        public int CallMinutes { get; set; }
        public double DataMB { get; set; }
        public int SMSCount { get; set; }
        public bool IsRoaming { get; set; }
    }
}
