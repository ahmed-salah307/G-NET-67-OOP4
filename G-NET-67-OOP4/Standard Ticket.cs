using System;
using System.Collections.Generic;
using System.Text;



namespace MovieTicketSystem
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
            base.PrintTicket();
            Console.WriteLine($"\n  Seat: {SeatNumber}");
        }
    }
}