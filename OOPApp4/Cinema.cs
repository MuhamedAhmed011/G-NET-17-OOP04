using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPApp4
{
    public class Cinema
    {
        public string CinemaName { get; set; }

        private Projector projector;
        private Ticket[] tickets = new Ticket[20];

        public Cinema(string cinemaName)
        {
            CinemaName = cinemaName;
            projector = new Projector();
        }
        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return true;
                }
            }

            return false;
        }
        public void PrintAllTickets()
        {
            foreach (Ticket ticket in tickets)
            {
                if (ticket != null)
                {
                    ticket.PrintTicket();
                }
            }
        }
        public void OpenCinema()
        {
            projector.Start();
        }
        public void CloseCinema()
        {
            projector.Stop();
        }
        public static void ProcessTicket(Ticket t)
        {
            if (t != null)
            {
                t.PrintTicket();
            }
        }
    }
}
