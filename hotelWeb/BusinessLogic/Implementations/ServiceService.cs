using hotelWeb.BusinessLogic.Generic;
using hotelWeb.BusinessLogic.Interfaces;
using hotelWeb.Model.Context;
using hotelWeb.Model.Data;
using hotelWeb.Repo.Generic;

namespace hotelWeb.BusinessLogic.Implementations
{
    public class ServiceService : GenericService<Service>, IServiceService
    {
        public ServiceService(IRepository<Service> repository, AppDbContext context) : base(repository, context)
        {
        }
    }
}
