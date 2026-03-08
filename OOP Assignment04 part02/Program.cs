using OOP_Assignment04_part02.Derived_Classes;

namespace OOP_Assignment04_part02
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Cinema cinema = new Cinema();
            cinema.openCinema();
            StandardTicket standardTicket = new StandardTicket("Inception" ,150 ,"A5");
            VIPTicket vipTicket = new VIPTicket("The Matrix", 300, true, 33.85m);
            IMAXTicket imaxTicket = new IMAXTicket("Avatar", 250, true);

            Console.WriteLine("================== Set Price Test ====================");
            Console.Write("Setting Price Directly : ");
            Console.WriteLine(standardTicket.setPrice(150));
            Console.Write("Setting Price with Multiplier : 100 x 1.5 :");
            Console.WriteLine(standardTicket.setPrice(100 , 1.5m));

            Console.WriteLine("=========================== All Tickets====================");
            cinema.AddTicket(standardTicket);
            cinema.AddTicket(vipTicket);
            cinema.AddTicket(imaxTicket);
            cinema.PrintAllTickets();
             Console.WriteLine("=========================== Process Ticket ====================");
            Cinema.ProcessTicket(vipTicket);
            cinema.CloseCinema();

        }
    }
}
