using hotelWeb.BusinessLogic.Generic;
using hotelWeb.BusinessLogic.Interfaces;
using hotelWeb.Model.Context;
using hotelWeb.Model.Data;
using hotelWeb.Model.Dto;
using hotelWeb.Repo;

namespace hotelWeb.BusinessLogic.Implementations
{
    public class UserSevice : GenericService<User>, IUserService
    {
        private readonly IUserRepository _repository;
        public UserSevice(IUserRepository repository, AppDbContext context)
            : base(repository, context)
        {
            _repository = repository;
        }
        public async Task<User?> GetProfileAsync(int userId)
        {
            return await _repository.GetByIdAsync(userId);
        }
        public async Task<User?> Login(string email, string password)
        {
            var user = await _repository.Login(email, password);
            if (user == null)
                return null;
            return user;
        }
        public async Task<User?> Resigter(RegisterDto registerDto)
        {
            return await _repository.Resigter(registerDto);
        }
    }
}
