using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TicketReservationSystem.Models;

namespace TicketReservationSystem.DataAccessLayer.Data;

public class AppDbContext : DbContext
{
    public DbSet<Ticket> Tickets { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(
            "Server=localhost\\SQLEXPRESS;Database=TicketDb;Trusted_Connection=True;TrustServerCertificate=True"
        );
    }
}

