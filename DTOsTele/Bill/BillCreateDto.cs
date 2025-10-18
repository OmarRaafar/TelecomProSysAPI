using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOsTele.Bill
{
    public class BillCreateDto
    {
        public int SubscriberId { get; set; }
        public string Month { get; set; } = "";
    }
}
