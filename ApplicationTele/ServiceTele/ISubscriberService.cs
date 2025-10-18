using DTOsTele.Subscriber;
using ModelTele;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationTele.ServiceTele
{
    public interface ISubscriberService
    {
        Task<IEnumerable<SubscriberReadDto>> GetAllAsync();

        Task<IEnumerable<SubscriberReadDto>> GetActiveAsync();

        Task<SubscriberReadDto?> GetByIdAsync(int id);

        Task<SubscriberReadDto> AddAsync(SubscriberCreateDto dto);

        Task<SubscriberReadDto?> UpdateAsync(int id, SubscriberUpdateDto dto);

        Task<bool> DeleteAsync(int id);
        Task<bool> ChangePlanAsync(int id, ChangePlanDto dto);
    }
}
