using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment04_part02
{
    internal class IMAXTicket : Ticket
    {
        private string _is3D;
        public bool Is3D
        {

            set
            {
                _is3D = value.ToString();
                if (_is3D == "True")
                {
                    Price += 30;
                    _is3D = "Yes";
                }
                else
                {
                    _is3D = "No";
                }
            }
        }
        public IMAXTicket(string moviename, decimal price, bool is3d)
        {
            MovieName = moviename;
            Price = price;
            Is3D = false;

        }

        public override void PrintTicket()
        {
            Console.WriteLine($" TicketID : {TicketID} | Movie Name : {MovieName} | Price : {Price}  " +
                $"| Price After Tax : {PriceAfterTax} | Is 3D : {_is3D}");
        }
    }
}
