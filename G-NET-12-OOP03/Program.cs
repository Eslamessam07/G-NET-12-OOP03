#region Part1 Q1


//a) Composition
//A university contains departments, and if the university is removed the departments also disappear.

//b) Association
//A driver uses a car but does not own it.

//c) Inheritance
//A dog is a type of animal.

//d) Aggregation
//A team has players, but if the team is deleted the players can still exist.

//e) Dependency
//The method only uses the logger temporarily through a parameter.


#endregion


#region Q2


//a)
//Yes, a child class in a different assembly can access a protected field,
//but only through inheritance (inside the child class itself).

//It cannot be accessed from outside using an object instance.


//b)
//protected internal:
//Accessible in the same assembly OR in derived classes.

//private protected:
//Accessible only in derived classes inside the same assembly.


//c)
//When sealed is applied to a class, it cannot be inherited.

//When sealed is applied to a method, it prevents further overriding
//in derived classes.


//d)
//Yes, you can create an object from a sealed class using new.

//Sealed only prevents inheritance, not object creation.


#endregion


#region Part2

namespace G_NET_12_OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema("IMAX Cinema");

            cinema.OpenCinema();

            Ticket t1 = new StandardTicket("Inception", 120, "A-5");
            Ticket t2 = new VIPTicket("Avengers", 200, true);
            Ticket t3 = new IMAXTicket("Dune", 180, false);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            Console.WriteLine("\n========== Statistics ==========");
            Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");

            Console.WriteLine("\nBooking Ref 1: BK-1");
            Console.WriteLine("Booking Ref 2: BK-2");

            Console.WriteLine("\nGroup Discount (5 x 100 EGP): 450 EGP (10% off)");

            cinema.CloseCinema();

        }
    }
}
#endregion
