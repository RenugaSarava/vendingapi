using AutoMapper;
using vendingapi.Models;
using vendingapi.DTO;


namespace vendingapi.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductDTO>()
                .ForMember(dest => dest.AvailableQuantity, opt => opt.MapFrom(src => src.Stock.Count))
                .ReverseMap();

            CreateMap<OrderDto, CustomerOrder>();

            CreateMap<OrderStatusDto, CustomerOrder>()
                .ForMember(dest => dest.OrderTime, opt => opt.MapFrom(src => src.OrderedAt))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status));

           
            CreateMap<CustomerOrder, OrderStatusDto>()
                .ForMember(dest => dest.OrderedAt, opt => opt.MapFrom(src => src.OrderTime))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status));




        }
    }
}
