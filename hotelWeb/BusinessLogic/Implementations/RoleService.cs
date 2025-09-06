using hotelWeb.BusinessLogic.Generic;
using hotelWeb.BusinessLogic.Interfaces;
using hotelWeb.Model.Context;
using hotelWeb.Model.Data;
using hotelWeb.Repo.Generic;

namespace hotelWeb.BusinessLogic.Implementations
{
    public class RoleService : GenericService<Role>, IRoleService
    {
        public RoleService(IRepository<Role> repository, AppDbContext context) : base(repository, context)
        {
        }
    }
}
