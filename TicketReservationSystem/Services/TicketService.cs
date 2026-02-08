using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketReservationSystem.Data;
using TicketReservationSystem.Models;

namespace TicketReservationSystem.Services;

public class TicketService
{
    private readonly AppDbContext _db;

    public TicketService(AppDbContext db)
    {
        _db = db;
    }

    public Ticket Reserve(string eventName, string customer, int seat)
    {
        if (seat < 1 || seat > 5)
            throw new Exception("SeatCount must be 1-5");

        var ticket = new Ticket
        {
            EventName = eventName,
            CustomerName = customer,
            SeatCount = seat,
            Status = TicketStatus.Reserved,
            CreatedAt = DateTime.Now
        };

        _db.Tickets.Add(ticket);
        _db.SaveChanges();
        return ticket;
    }

    public void Pay(int id)
    {
        var ticket = GetTicket(id);

        if (ticket.Status != TicketStatus.Reserved)
            throw new Exception("Only Reserved tickets can be paid");

        ticket.Status = TicketStatus.Paid;
        _db.SaveChanges();
    }

    public void Cancel(int id)
    {
        var ticket = GetTicket(id);

        if (ticket.Status == TicketStatus.Expired)
            throw new Exception("Expired ticket cannot be changed");

        ticket.Status = TicketStatus.Cancelled;
        _db.SaveChanges();
    }

    public void Expire()
    {
        var expired = _db.Tickets
            .Where(t => t.Status == TicketStatus.Reserved &&
                        (DateTime.Now - t.CreatedAt).TotalMinutes >= 30)
            .ToList();

        foreach (var t in expired)
            t.Status = TicketStatus.Expired;

        _db.SaveChanges();
    }

    public void Stats()
    {
        foreach (var s in Enum.GetValues<TicketStatus>())
        {
            int count = _db.Tickets.Count(t => t.Status == s);
            Console.WriteLine($"{s}: {count}");
        }

        int soldSeats = _db.Tickets
            .Where(t => t.Status == TicketStatus.Paid)
            .Sum(t => t.SeatCount);

        Console.WriteLine($"Sold seats: {soldSeats}");
    }

    private Ticket GetTicket(int id)
    {
        var ticket = _db.Tickets.Find(id);
        if (ticket == null)
            throw new Exception("Ticket not found");

        return ticket;
    }
}
