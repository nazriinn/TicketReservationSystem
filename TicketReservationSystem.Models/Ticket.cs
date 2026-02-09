using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketReservationSystem.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string EventName { get; set; }
        public string CustomerName { get; set; }
        public int SeatCount { get; set; }
        public TicketStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
