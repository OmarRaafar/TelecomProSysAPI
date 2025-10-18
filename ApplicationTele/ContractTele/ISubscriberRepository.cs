using ModelTele;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationTele.ContractTele
{
    public interface ISubscriberRepository : IGenaricRepository<Subscriber>
    {
        Task<IEnumerable<Subscriber>> GetActiveSubscribersAsync();
    }
}
