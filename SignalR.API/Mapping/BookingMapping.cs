using AutoMapper;
using SignalR.DtoLayer.BookingDto;
using SignalR.EntityLayer.Entites;

namespace SignalR.API.Mapping
{
    public class BookingMapping : Profile
    {
        public BookingMapping()
        {
             CreateMap<Booking, ResultBookingDto>().ReverseMap();
             CreateMap<Booking, CreateBookingDto>().ReverseMap();
             CreateMap<Booking, UpdateBookingDto>().ReverseMap();
             CreateMap<Booking, GetBookingDto>().ReverseMap();
        }
    }
}
