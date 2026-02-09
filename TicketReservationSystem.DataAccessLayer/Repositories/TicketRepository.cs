using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketReservationSystem.Models;
using TicketReservationSystem.DataAccessLayer.Data;

namespace TicketReservationSystem.DataAccessLayer.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly AppDbContext _db;

    public TicketRepository(AppDbContext db)
    {
        _db = db;
    }

    public Ticket GetById(int id)
    {
        var ticket = _db.Tickets.Find(id);
        if (ticket == null)
            throw new Exception("Ticket not found");
        return ticket;
    }

    public List<Ticket> GetAll()
    {
        return _db.Tickets.ToList();
    }

    public void Add(Ticket ticket)
    {
        _db.Tickets.Add(ticket);
        _db.SaveChanges();
    }

    public void Save()
    {
        _db.SaveChanges();
    }
}
