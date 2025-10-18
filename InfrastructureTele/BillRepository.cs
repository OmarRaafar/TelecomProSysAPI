using ApplicationTele.ContractTele;
using DbContextTele;
using ModelTele;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureTele
{
    public class BillRepository : GenericRepository<Bill>, IBillRepository
    {
        public BillRepository(DbTelecomContext context) : base(context)
        {
        }
    }
}
