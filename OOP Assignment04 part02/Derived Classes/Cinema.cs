using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment04_part02.Derived_Classes
{
    internal class Cinema
    {
        public string CinnemaName { get; set; }
        private Projector _projector;

        public Ticket[] Tickets;
        public Cinema()
        {
            _projector = new Projector();
            Tickets = new Ticket[20];
        }

        public void openCinema()
        {
            Console.WriteLine("================== Cinma Opened ======================");
            _projector.TurnOn();
        }
        public bool AddTicket(Ticket ticket)
        {
            for (int i = 0; i < Tickets.Length; i++)
            {
                if (Tickets[i] == null)
                {
                    Tickets[i] = ticket;
                    return true;
                }
            }
            Console.WriteLine("Cinema is full. Cannot add more tickets.");
            return false;
        }

        public void PrintAllTickets()
        {
            foreach (var ticket in Tickets)
            {
                if (ticket != null)
                {
                    ticket.PrintTicket();
                }
            }
        }

        public static void ProcessTicket(Ticket ticket)
        {
             ticket.PrintTicket();
        }
        public void CloseCinema()
        {
            Console.WriteLine("================== Cinma Closed ======================");
            _projector.TurnOff();
        }
    }
}
