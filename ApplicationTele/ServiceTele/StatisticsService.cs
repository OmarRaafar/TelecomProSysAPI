using ApplicationTele.ContractTele;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationTele.ServiceTele
{
    public interface IStatisticsService
    {
        Task<IEnumerable<object>> GetTopConsumersAsync(string type, int limit);
        Task<object> GetRevenueAsync(string from, string to);
    }

    public class StatisticsService : IStatisticsService
    {
        private readonly IUsageRecordRepository _usageRepo;
        private readonly IBillRepository _billRepo;

        public StatisticsService(IUsageRecordRepository usageRepo, IBillRepository billRepo)
        {
            _usageRepo = usageRepo;
            _billRepo = billRepo;
        }

        /// <summary>
        /// أعلى المستخدمين استهلاكًا
        /// </summary>
        /// <param name="type"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<IEnumerable<object>> GetTopConsumersAsync(string type, int limit)
        {
            var usage = await _usageRepo.GetAllAsync();
            var query = usage.AsQueryable();

            return type switch
            {
                "calls" => query.OrderByDescending(u => u.CallMinutes).Take(limit)
                        .Select(u => new { u.SubscriberId, u.CallMinutes }),
                "data" => query.OrderByDescending(u => u.DataMB).Take(limit)
                        .Select(u => new { u.SubscriberId, u.DataMB }),
                _ => query.OrderByDescending(u => u.TotalCost).Take(limit)
                        .Select(u => new { u.SubscriberId, u.TotalCost })
            };
        }
        /// <summary>
        /// الايردات في فترة محددة
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        public async Task<object> GetRevenueAsync(string from, string to)
        {
            var bills = await _billRepo.GetAllAsync();
            var data = bills.Where(b => string.Compare(b.Month, from) >= 0 && string.Compare(b.Month, to) <= 0);

            return new
            {
                From = from,
                To = to,
                TotalRevenue = data.Sum(b => b.FinalAmount),
                TotalSubscribers = data.Select(b => b.SubscriberId).Distinct().Count()
            };
        }
    }
}
