namespace HomeYar.Domain.Core.Entities;

public class Offer : BaseClass
{
    public int ExpertId { get; set; }
    public Expert Expert { get; set; }
    public int ServiceRequestId { get; set; }
    public ServiceRequest ServiceRequest { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; }
    public bool IsAccepted { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
