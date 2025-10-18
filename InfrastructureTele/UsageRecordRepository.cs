using ApplicationTele.ContractTele;
using DbContextTele;
using ModelTele;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureTele
{
    public class UsageRecordRepository : GenericRepository<UsageRecord>, IUsageRecordRepository
    {
        public UsageRecordRepository(DbTelecomContext context) : base(context)
        {
        }
    }
}
