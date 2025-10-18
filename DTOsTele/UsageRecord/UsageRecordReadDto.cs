using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOsTele.UsageRecord
{
    public class UsageRecordReadDto
    {
        public int Id { get; set; }
        public int SubscriberId { get; set; }
        public string? SubscriberName { get; set; }
        public int CallMinutes { get; set; }
        public double DataMB { get; set; }
        public int SMSCount { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsRoaming { get; set; }
        public decimal CallsCost { get; set; }
        public decimal DataCost { get; set; }
        public decimal SmsCost { get; set; }
        public decimal TotalCost { get; set; }
    }
}
