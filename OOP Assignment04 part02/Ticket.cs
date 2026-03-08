using OOP_Assignment04_part02.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment04_part02
{
    internal class Ticket
    {
        private string _movieName;
        private decimal _price;
        public TicketType TicketType { get; set; }
        public Seat Seat { get; set; }
        public static int TicketCounter = 0;

        public string MovieName
        {
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Movie name cannot be null or empty.");
                }
                _movieName = value;
            }
            get
            {
                return _movieName;
            }
        }
        public decimal Price
        {
            set
            {
                if (value > 0)
                    _price = value;
                else
                    Console.WriteLine("Price must be a positive value.");
                return;
            }
            get
            {
                return _price;
            }
        }

        public int TicketID { get; }
        public decimal PriceAfterTax => Math.Round(_price * (decimal)1.14);

        public Ticket()
        {
            Seat seat = new Seat();
            seat.Row = 'A';
            seat.Number = 1;
            Price = 200;
            TicketType = TicketType.Standard;
            TicketCounter++;
            TicketID = TicketCounter;
        }
        public Ticket(string movieName, TicketType type, Seat seat, decimal price)
        {
            MovieName = movieName;
            TicketType = type;
            Seat = seat;
            Price = _price;
            TicketCounter++;
            TicketID = TicketCounter;
        }
        public Ticket(string moviename, decimal price)
        {
            MovieName = moviename;
            Price = price;
        }
        public static int GetTotalTicketsSold()
        {
            return TicketCounter;
        }
        public override string ToString()
        {
            return $"Ticket ID: #{TicketID} | {MovieName} | Type: {TicketType}| Seat: {Seat.Row} - {Seat.Number} | Price: {Price} EGP, Price After Tax: {PriceAfterTax} EGP ";
        }

        public virtual void PrintTicket()
        {
            Console.WriteLine($" TicketID : {TicketID} | Movie Name : {MovieName} | Price : {Price}  | Price After Tax : {PriceAfterTax}");
        }


        public decimal setPrice( decimal price)
        {

            if (price > 0)
                _price = price;
            else
                Console.WriteLine("Price must be a positive value.");
            return _price;
        }

        public decimal setPrice(decimal basePrice , decimal multiplier)
        {
            return basePrice * multiplier;
           
        }
    }

}
