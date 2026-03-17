using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPApp4
{
    public class Ticket
    {
        private string movieName;
        private decimal price;
        private static int counter = 0;

        public int TicketId { get; }

        public string MovieName
        {
            get { return movieName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    movieName = value;
            }
        }
        public decimal Price
        {
            get { return price; }
            protected set
            {
                if (value > 0)
                    price = value;
            }
        }
        public decimal PriceAfterTax
        {
            get { return price * 1.14m; }
        }

        public Ticket(string movieName, decimal price)
        {
            MovieName = movieName;
            Price = price;

            counter++;
            TicketId = counter;
        }
        public virtual void PrintTicket()
        {
            Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price} | After Tax: {PriceAfterTax}");
        }
        public void SetPrice(decimal newPrice)
        {
            Price = newPrice;
        }
        public void SetPrice(decimal basePrice, decimal multiplier)
        {
            Price = basePrice * multiplier;
        }
        public static int GetTotalTickets()
        {
            return counter;
        }
    }
}
