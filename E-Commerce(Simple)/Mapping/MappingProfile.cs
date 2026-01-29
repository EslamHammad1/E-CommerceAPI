using AutoMapper;

namespace E_Commerce_Simple_.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Add your mappings here   
            // CreateMap<Models.User, DTOs.UserDTO>();
            CreateMap<Models.Product, DTOs.ProductDTO>();
            CreateMap<Models.CartItem, DTOs.CartItemDTO>();


        }
    }
}
