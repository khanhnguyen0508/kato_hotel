using hotelWeb.Model.Context;
using hotelWeb.Repo.Generic;

namespace hotelWeb.BusinessLogic.Generic
{
    public class GenericService<T> : IGenericService<T> where T : class
    {
        private readonly AppDbContext _appDbContext;
        private readonly IRepository<T> _repository;
        public GenericService(IRepository<T> repository, AppDbContext context)
        {
            _repository = repository;
            _appDbContext = context;
        }

        public async Task CreateAsync(T entity)
        {
            await _repository.CreateAsync(entity);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var enity = await _repository.GetByIdAsync(id);
            if (enity != null)
            {
                _repository.DeleteAsync(enity);
                await _appDbContext.SaveChangesAsync();
            }
        }

        public Task<IEnumerable<T>> GetAllAsync()
        {
            return _repository.GetAllAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public Task UpdateAsync(T entity)
        {
            _repository.UpdateAsync(entity);
            return _appDbContext.SaveChangesAsync();
        }
    }
}
