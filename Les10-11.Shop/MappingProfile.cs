using AutoMapper;
using Shop.Domain.Models;
using Shop.WebApi.Requests;
using Shop.WebApi.Responses;


namespace Les10_11.Shop
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Toy, ToyResponse>()
                .ReverseMap();
            CreateMap<ToyRequest, Toy>();
        }
    }
}
