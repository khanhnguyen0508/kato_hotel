using hotelWeb.Model.Data;
using hotelWeb.Model.Enum;
using Stateless;

namespace hotelWeb.BusinessLogic.StateMachines
{
    public class BookingStateMachine
    {
        private readonly StateMachine<BookingStatus, string> _machine;
        private readonly Booking _booking;

        public BookingStateMachine(Booking booking)
        {
            _booking = booking;

            _machine = new StateMachine<BookingStatus, string>(
                () => _booking.Status,
                s => _booking.Status = s
            );

            _machine.Configure(BookingStatus.Booking)
                    .Permit("Complete", BookingStatus.Completed);

            _machine.Configure(BookingStatus.Completed)
                    .OnEntry(() => _booking.Room.StatusId = RoomStatus.Empty);
        }

        public void CompleteBooking()
        {
            _machine.Fire("Complete");
        }
    }
}
