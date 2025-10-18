using AutoMapper;
using DTOsTele.Bill;
using DTOsTele.Subscriber;
using DTOsTele.UsageRecord;
using ModelTele;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationTele.MapperTele
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Subscriber, SubscriberReadDto>();

            CreateMap<SubscriberCreateDto, Subscriber>()
                .ForMember(dest => dest.Active, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.ActivatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<SubscriberUpdateDto, Subscriber>();
            CreateMap<Bill, BillReadDto>()
                       .ForMember(dest => dest.SubscriberName,
                                  opt => opt.MapFrom(src => src.Subscriber != null ? src.Subscriber.Name : ""));

            CreateMap<UsageRecord, UsageRecordReadDto>()
             .ForMember(dest => dest.SubscriberName, opt => opt.MapFrom(src => src.Subscriber.Name));

            CreateMap<UsageRecordCreateDto, UsageRecord>();
            CreateMap<UsageRecordBulkDto, UsageRecord>();

        }
    }
}
