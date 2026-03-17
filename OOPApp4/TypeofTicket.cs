using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPApp4
{
    internal class TypeofTicket
    {
        public class StandardTicket : Ticket
        {
            public string SeatNumber { get; set; }

            public StandardTicket(string movieName, decimal price, string seatNumber)
                : base(movieName, price)
            {
                SeatNumber = seatNumber;
            }

            public override void PrintTicket()
            {
                Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price} | After Tax: {PriceAfterTax} | Seat: {SeatNumber}");
            }
        }

        public class VIPTicket : Ticket
        {
            public bool LoungeAccess { get; set; }
            public decimal ServiceFee { get; } = 50;
            public VIPTicket(string movieName, decimal price, bool loungeAccess)
                : base(movieName, price)
            {
                LoungeAccess = loungeAccess;
            }

            public override void PrintTicket()
            {
                string access = LoungeAccess ? "Yes" : "No";
                Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price} | After Tax: {PriceAfterTax} | Lounge: {access} | Service Fee: {ServiceFee}");
            }
        }

        public class IMAXTicket : Ticket
        {
            public bool Is3D { get; set; }

            public IMAXTicket(string movieName, decimal price, bool is3D)
                : base(movieName, is3D ? price + 30 : price)
            {
                Is3D = is3D;
            }

            public override void PrintTicket()
            {
                string mode = Is3D ? "Yes" : "No";
                Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price} | After Tax: {PriceAfterTax} | IMAX 3D: {mode}");
            }
        }
    }
}
