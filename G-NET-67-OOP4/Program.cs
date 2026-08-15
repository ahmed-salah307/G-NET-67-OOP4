using MovieTicketSystem;

namespace G_NET_67_OOP4
{
    internal class Program
    {

         
        public static void ProcessTicket(Ticket t)
        {
            t.PrintTicket();
        }
        static void Main(string[] args)
        {
            #region Q1
            /*
             
             Static Binding (Early Binding):
            
             The method call is resolved at compile-time by the compiler based on the object's reference type
             It occurs with overloaded methods, static methods, private methods, and non-virtual methods



             Dynamic Binding (Late Binding):
            
             The method call is resolved at runtime by the CLR based on the actual runtime object
            type using the Virtual Method Table (VTable)
            It occurs when calling virtual or override methods through a base reference
             
             */
            #endregion
            #region Q2
            /*
             
             Method Overloading:

            Same method name, but different parameter list (number, types, or order) within the same class (or inherited scope)

            Represents Compile-time Polymorphism

           Return type can be different, but parameters must differ




          Method Overriding:

            Redefining a base class method in a child class with the exact same signature (same name, same parameters, and same return type)

            Runtime Polymorphism

            Requires virtual  keywords in the base class and override in the child class
             */
            #endregion
            #region Q3
            /*
             
             virtual: Applied to a base class method to allow derived classes to override its implementation

             override: Applied to a child class method to replace/redefine the implementation provided by the base class

               abstract: Applied in abstract base classes to declare a method without a body, forcing derived classes to implement it
 
               new (Method Hiding): Used in a child class to hide an inherited base method without overriding it dynamically (breaks polymorphism dynamic dispatch)
             
             */
            #endregion

            #region PROJECT
            // a. Create a Cinema and open it
            Cinema cinema = new Cinema("Galaxy Cinema");
            cinema.OpenCinema();

            // Testing SetPrice Overloading
            Console.WriteLine("\n========== SetPrice Test ==========");
            StandardTicket testTicket = new StandardTicket("Test Movie", 100m, "A-1");

            testTicket.SetPrice(150m);
            Console.WriteLine($"Setting price directly: {testTicket.Price}");

            testTicket.SetPrice(100m, 1.5m);
            Console.WriteLine($"Setting price with multiplier: 100 x 1.5 = {testTicket.Price}");

            // b. Create one of each ticket type
            StandardTicket t1 = new StandardTicket("Inception", 150m, "A-5");
            VIPTicket t2 = new VIPTicket("Avengers", 200m, true);
            IMAXTicket t3 = new IMAXTicket("Dune", 180m, false);

            // d. Add all tickets to Cinema
            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            // Call PrintAllTickets()
            cinema.PrintAllTickets();

            // e. Call ProcessTicket() with one ticket
            Console.WriteLine("\n========== Process Single Ticket ==========");
            ProcessTicket(t2);

            // f. Close Cinema
            cinema.CloseCinema();
            #endregion
        }
    }
}
