using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment04_part02
{
    internal class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string moviename, decimal price, string seat)
        {
            MovieName = moviename;
            Price = price;
            SeatNumber = seat;

        }

        public override void PrintTicket()
        {
            {
                Console.WriteLine($" TicketID : {TicketID} | Movie Name : {MovieName} | Price : {Price}  | Price After Tax : {PriceAfterTax} | Seat Number : {SeatNumber}");
            }
        }
    }
}
