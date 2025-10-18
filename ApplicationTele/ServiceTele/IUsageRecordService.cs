using DTOsTele.UsageRecord;
using ModelTele;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationTele.ServiceTele
{
    public interface IUsageRecordService
    {
        Task<IEnumerable<UsageRecordReadDto>> GetAllAsync();
        Task<UsageRecordReadDto?> GetByIdAsync(int id);
        Task<UsageRecordReadDto> AddAsync(UsageRecordCreateDto record);
        Task AddBulkAsync(IEnumerable<UsageRecordBulkDto> records);
        Task<bool> DeleteAsync(int id);
    }
}
