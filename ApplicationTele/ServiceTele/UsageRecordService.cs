using ApplicationTele.ContractTele;
using AutoMapper;
using DTOsTele.UsageRecord;
using ModelTele;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationTele.ServiceTele
{
    public class UsageRecordService : IUsageRecordService
    {
        private readonly IUsageRecordRepository _usageRepo;
        private readonly IMapper _mapper;

        public UsageRecordService(IUsageRecordRepository usageRepo, IMapper mapper)
        {
            _usageRepo = usageRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UsageRecordReadDto>> GetAllAsync()
        {
            var records = await _usageRepo.GetAllAsync();
            return _mapper.Map<IEnumerable<UsageRecordReadDto>>(records);
        }

        public async Task<UsageRecordReadDto?> GetByIdAsync(int id)
        {
            var record = await _usageRepo.GetByIdAsync(id);
            return _mapper.Map<UsageRecordReadDto?>(record);
        }

        public async Task<UsageRecordReadDto> AddAsync(UsageRecordCreateDto dto)
        {
            var entity = _mapper.Map<UsageRecord>(dto);
            entity.Timestamp = DateTime.Now;

            await _usageRepo.AddAsync(entity);
            await _usageRepo.SaveChangesAsync();

            return _mapper.Map<UsageRecordReadDto>(entity);
        }

        public async Task AddBulkAsync(IEnumerable<UsageRecordBulkDto> dtos)
        {
            foreach (var dto in dtos)
            {
                var record = _mapper.Map<UsageRecord>(dto);
                record.Timestamp = DateTime.Now;
                await _usageRepo.AddAsync(record);
            }

            await _usageRepo.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await _usageRepo.DeleteAsync(id);
            await _usageRepo.SaveChangesAsync();
            return true;
        }
    }
}
