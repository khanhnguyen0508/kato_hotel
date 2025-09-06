using hotelWeb.BusinessLogic.Generic;
using hotelWeb.BusinessLogic.Interfaces;
using hotelWeb.Model.Context;
using hotelWeb.Model.Data;
using hotelWeb.Repo.Generic;

namespace hotelWeb.BusinessLogic.Implementations
{
    public class RoomTypeService : GenericService<RoomType>, IRoomTypeService
    {
        public RoomTypeService(IRepository<RoomType> repository, AppDbContext context) : base(repository, context)
        {
        }
    }
}
