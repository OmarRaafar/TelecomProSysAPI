using ApplicationTele.ContractTele;
using DbContextTele;
using Microsoft.EntityFrameworkCore;
using ModelTele;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureTele
{
    public class SubscriberRepository : GenericRepository<Subscriber>, ISubscriberRepository
    {
        public SubscriberRepository(DbTelecomContext context) : base(context)
        {
        }

        public async  Task<IEnumerable<Subscriber>> GetActiveSubscribersAsync()
        {
            return await _context.Subscriber
                       .Where(s => s.Active == true)
                       .ToListAsync();
        }
    }
}
