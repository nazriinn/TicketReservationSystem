using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketReservationSystem.Models;
using TicketReservationSystem.DataAccessLayer.Repositories;
namespace TicketReservationSystem.BusinessLogicLayer.Services;


public class TicketService
{
    private readonly ITicketRepository _repo;

    public TicketService(ITicketRepository repo)
    {
        _repo = repo;
    }

    public void Reserve(string eventName, string customer, int seat)
    {
        if (seat < 1 || seat > 5)
            throw new Exception("Seat count must be between 1 and 5");

        var ticket = new Ticket
        {
            EventName = eventName,
            CustomerName = customer,
            SeatCount = seat,
            Status = TicketStatus.Reserved,
            CreatedAt = DateTime.Now
        };

        _repo.Add(ticket);
    }

    public void Pay(int id)
    {
        var ticket = _repo.GetById(id);

        if (ticket.Status != TicketStatus.Reserved)
            throw new Exception("Only Reserved tickets can be paid");

        ticket.Status = TicketStatus.Paid;
        _repo.Save();
    }

    public void Cancel(int id)
    {
        var ticket = _repo.GetById(id);

        if (ticket.Status == TicketStatus.Expired)
            throw new Exception("Expired ticket cannot be changed");

        ticket.Status = TicketStatus.Cancelled;
        _repo.Save();
    }

    public void Expire()
    {
        var tickets = _repo.GetAll()
            .Where(t => t.Status == TicketStatus.Reserved &&
                        (DateTime.Now - t.CreatedAt).TotalMinutes >= 30)
            .ToList();

        foreach (var t in tickets)
            t.Status = TicketStatus.Expired;

        _repo.Save();
    }
}
