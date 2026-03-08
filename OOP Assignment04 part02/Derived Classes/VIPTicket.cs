using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment04_part02
{
    internal class VIPTicket : Ticket
    {
        private bool _loungeAccess;
        public bool LoungeAccess
        {
            set
            {
                _loungeAccess = value;

                if (value)
                {
                    Price += 100;
                }
            }
            get
            {
                return _loungeAccess;
            }
        }

        public decimal ServiceFee = 50;
        public VIPTicket(string moviename, decimal price, bool lounge, decimal servicefee)
        {
            MovieName = moviename;
            Price = price;
            LoungeAccess = lounge;
            ServiceFee = servicefee;

        }

        public override void PrintTicket()
        {
                Console.WriteLine($" TicketID : {TicketID} | Movie Name : {MovieName} | Price : {Price}  " +
                    $"| Price After Tax : {PriceAfterTax} | Lonunge Access : {(LoungeAccess ? "Yes" : "No")} | Service Fee : {ServiceFee}");

        }
    }

   
}
