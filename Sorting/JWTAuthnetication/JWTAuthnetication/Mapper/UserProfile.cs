using AutoMapper;
using JWTAuthentication.DTOModels;
using JWTAuthnetication.Model;

namespace JWTAuthentication.Mapper
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<RegisterUserDto, User>();
        }
    }
}
