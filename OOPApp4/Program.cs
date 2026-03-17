using static OOPApp4.TypeofTicket;

namespace OOPApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            //Q1:
            //Static binding is decided during compilation
            //Dynamic binding is decided runtime

            //Q2:
            //Method overloading means using the same method name in same class but with different parameters.
            //Method overriding happens when a subclass provides its own version of a method already defined in the parent class.

            //Q3:
            //virtual: Allows a method in the base class to be overridden.
            //override: Provides a new implementation in the derived class. 
            #endregion

            #region Part02
            Cinema cinema = new Cinema("IMAX Cinema");

            Console.WriteLine("========== Cinema Opened ==========");
            cinema.OpenCinema();
            Console.WriteLine();

            StandardTicket t1 = new StandardTicket("Inception", 100, "A-5");
            VIPTicket t2 = new VIPTicket("Avengers", 200, true);
            IMAXTicket t3 = new IMAXTicket("Dune", 180, false);

            Console.WriteLine("========== SetPrice Test ==========");
            t1.SetPrice(150);
            Console.WriteLine("Setting price directly: 150");

            t1.SetPrice(100, 1.5m);
            Console.WriteLine("Setting price with multiplier: 100 x 1.5 = " + t1.Price);
            Console.WriteLine();

            Console.WriteLine("========== All Tickets ==========");
            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();
            Console.WriteLine();

            Console.WriteLine("========== Process Single Ticket ==========");
            Cinema.ProcessTicket(t2);
            Console.WriteLine();

            Console.WriteLine("========== Cinema Closed ==========");
            cinema.CloseCinema(); 
            #endregion
        }
    }
}
