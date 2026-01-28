using AutoMapper;
using SignalR.DtoLayer.Discount;
using SignalR.EntityLayer.Entites;

namespace SignalR.API.Mapping
{
    public class DiscountMapping : Profile
    {
        public DiscountMapping()
        {
             CreateMap<Discount, ResultDiscountDto>().ReverseMap();
             CreateMap<Discount, UpdateDiscountDto>().ReverseMap();
             CreateMap<Discount, GetDiscountDto>().ReverseMap();
             CreateMap<Discount, CreateDiscountDto>().ReverseMap();
        }
    }
}
