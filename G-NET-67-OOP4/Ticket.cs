using System;
using System.Collections.Generic;
using System.Text;



namespace MovieTicketSystem
{
    public class Ticket
    {
        private static int ticketCounter = 0;

        public int TicketId { get; private set; }
        public string MovieName { get; set; }

        private decimal price;
        public decimal Price
        {
            get => price;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Price must be greater than 0.");
                price = value;
            }
        }

        public decimal PriceAfterTax => Price * 1.14m;

        public Ticket(string movieName, decimal price)
        {
            TicketId = ++ticketCounter;
            MovieName = movieName;
            Price = price;
        }

        // Method Overloading 1: Direct Price Set
        public void SetPrice(decimal newPrice)
        {
            Price = newPrice;
        }

        // Method Overloading 2: Base Price * Multiplier
        public void SetPrice(decimal basePrice, decimal multiplier)
        {
            Price = basePrice * multiplier;
        }

        // Virtual method for Dynamic Binding
        public virtual void PrintTicket()
        {
            Console.Write($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP");
        }

        public static int GetTotalTickets()
        {
            return ticketCounter;
        }
    }
}
