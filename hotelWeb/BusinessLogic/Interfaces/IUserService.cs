using hotelWeb.BusinessLogic.Generic;
using hotelWeb.Model.Data;
using hotelWeb.Model.Dto;

namespace hotelWeb.BusinessLogic.Interfaces
{
    public interface IUserService : IGenericService<User>
    {
        Task<User?> Login(string email, string password);
        Task<User?> GetProfileAsync(int userId);
        Task<User?> Resigter(RegisterDto registerDto);
    }
}
