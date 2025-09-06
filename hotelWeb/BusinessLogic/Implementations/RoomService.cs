using hotelWeb.BusinessLogic.Generic;
using hotelWeb.BusinessLogic.Interfaces;
using hotelWeb.Model.Context;
using hotelWeb.Model.Data;
using hotelWeb.Repo.Generic;

namespace hotelWeb.BusinessLogic.Implementations
{
    public class RoomService : GenericService<Room>, IRoomService
    {
        public RoomService(IRepository<Room> repository, AppDbContext context) : base(repository, context)
        {
        }
    }
}
