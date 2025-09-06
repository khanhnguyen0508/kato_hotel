using hotelWeb.Model.Data;
using hotelWeb.Model.Dto;
using hotelWeb.Repo.Generic;

namespace hotelWeb.Repo
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> Login(string username, string password);
        Task<User?> GetProfileAsync(int id);
        Task<User?> Resigter(RegisterDto registerDto);
    }
}
