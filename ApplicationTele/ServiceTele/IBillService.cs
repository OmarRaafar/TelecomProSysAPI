using DTOsTele.Bill;
using ModelTele;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationTele.ServiceTele
{
    public interface IBillService
    {
        Task<BillReadDto> GenerateBillAsync(int subscriberId, string month);
        Task<BillReadDto> GetBillByMonthAsync(int subscriberId, string month);



    }
}
