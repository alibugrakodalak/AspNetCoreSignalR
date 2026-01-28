using AutoMapper;
using SignalR.DtoLayer.ContactDto;
using SignalR.EntityLayer.Entities;

namespace SignalR.API.Mapping
{
    public class ContactMapping : Profile
    {
        public ContactMapping()
        {
             CreateMap<ContactUs, ResultContactDto>().ReverseMap();
             CreateMap<ContactUs, GetContactDto>().ReverseMap();
             CreateMap<ContactUs, UpdateContactDto>().ReverseMap();
             CreateMap<ContactUs, CreateContactDto>().ReverseMap();
        }
    }
}
