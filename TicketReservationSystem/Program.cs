using TicketReservationSystem.DataAccessLayer.Data;
using TicketReservationSystem.DataAccessLayer.Repositories;
using TicketReservationSystem.BusinessLogicLayer.Services;
class Program
{
    static void Main(string[] args)
    {
        using var db = new AppDbContext();
        ITicketRepository repo = new TicketRepository(db);
        var service = new TicketService(repo);

        if (args.Length == 0)
        {
            Console.WriteLine("Command required");
            return;
        }

        try
        {
            switch (args[0])
            {
                case "reserve":
                    service.Reserve(args[1], args[2], int.Parse(args[3]));
                    Console.WriteLine("Ticket reserved");
                    break;

                case "pay":
                    service.Pay(int.Parse(args[1]));
                    Console.WriteLine("Ticket paid");
                    break;

                case "cancel":
                    service.Cancel(int.Parse(args[1]));
                    Console.WriteLine("Ticket cancelled");
                    break;

                case "expire":
                    service.Expire();
                    Console.WriteLine("Expired tickets updated");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
