using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketReservationSystem.Models;

namespace TicketReservationSystem.DataAccessLayer.Repositories;

public interface ITicketRepository
{
    Ticket GetById(int id);
    List<Ticket> GetAll();
    void Add(Ticket ticket);
    void Save();
}

