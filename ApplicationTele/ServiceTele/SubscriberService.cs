using ApplicationTele.ContractTele;
using AutoMapper;
using DTOsTele.Subscriber;
using ModelTele;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationTele.ServiceTele
{
    public class SubscriberService : ISubscriberService
    {
        private readonly ISubscriberRepository _subscriberRepo;
        private readonly IMapper _mapper;

        public SubscriberService(ISubscriberRepository subscriberRepo, IMapper mapper)
        {
            _subscriberRepo = subscriberRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SubscriberReadDto>> GetAllAsync()
        {
            var subscribers = await _subscriberRepo.GetAllAsync();
            return _mapper.Map<IEnumerable<SubscriberReadDto>>(subscribers);
        }

        public async Task<IEnumerable<SubscriberReadDto>> GetActiveAsync()
        {
            var activeSubs = await _subscriberRepo.GetActiveSubscribersAsync();
            return _mapper.Map<IEnumerable<SubscriberReadDto>>(activeSubs);
        }

        public async Task<SubscriberReadDto?> GetByIdAsync(int id)
        {
            var subscriber = await _subscriberRepo.GetByIdAsync(id);
            return _mapper.Map<SubscriberReadDto?>(subscriber);
        }

        public async Task<SubscriberReadDto> AddAsync(SubscriberCreateDto dto)
        {
            var entity = _mapper.Map<Subscriber>(dto); 
            await _subscriberRepo.AddAsync(entity);
            await _subscriberRepo.SaveChangesAsync();
            return _mapper.Map<SubscriberReadDto>(entity); 
        }

        public async Task<SubscriberReadDto?> UpdateAsync(int id, SubscriberUpdateDto dto)
        {
            var existing = await _subscriberRepo.GetByIdAsync(id);
            if (existing == null)
                return null;

            _mapper.Map(dto, existing);
           await  _subscriberRepo.UpdateAsync(existing);
            await _subscriberRepo.SaveChangesAsync();

            return _mapper.Map<SubscriberReadDto>(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
    
            await _subscriberRepo.DeleteAsync(id);
            await _subscriberRepo.SaveChangesAsync();
            return true;
        }


        public async Task<bool> ChangePlanAsync(int id, ChangePlanDto dto)
        {
            var subscriber = await _subscriberRepo.GetByIdAsync(id);
            if (subscriber == null) return false;

            subscriber.PlanType = dto.PlanType;
            subscriber.PlanFee = dto.PlanFee;

            await _subscriberRepo.UpdateAsync(subscriber);
            await _subscriberRepo.SaveChangesAsync();
            return true;
        }

    }
}
