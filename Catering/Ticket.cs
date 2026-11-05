namespace Catering;

public class Ticket
{
    public double TicketPrices1 { get; set; }

    public double TicketPrices2 { get; set; }
    
    public double TicketPrices3 { get; set; }

    public Ticket(double ticketPrices1, double ticketPrices2, double ticketPrices3)
    {
        TicketPrices1 = ticketPrices1;
        TicketPrices2 = ticketPrices2;
        TicketPrices3 = ticketPrices3;
    }
}