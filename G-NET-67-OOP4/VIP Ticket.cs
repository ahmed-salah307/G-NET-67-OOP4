using System;
using System.Collections.Generic;
using System.Text;



namespace MovieTicketSystem
{
    public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; } = 50m;

        public VIPTicket(string movieName, decimal price, bool loungeAccess = true)
            : base(movieName, price)
        {
            LoungeAccess = loungeAccess;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            string loungeStr = LoungeAccess ? "Yes" : "No";
            Console.WriteLine($"\n  Lounge: {loungeStr} | Service Fee: {ServiceFee} EGP");
        }
    }
}
