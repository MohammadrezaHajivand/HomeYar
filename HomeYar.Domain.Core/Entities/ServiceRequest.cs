using HomeYar.Domain.Core.Enums;

namespace HomeYar.Domain.Core.Entities;

public class ServiceRequest : BaseClass
{
    public string Description { get; set; }
    public decimal BasePrice { get; set; }
    public List<Image> ImagesPath { get; set; } = [];
    public DateTime RequestedDate { get; set; }
    public RequestStatus Status { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; }
    public int ServiceId { get; set; }
    public HomeServices Service { get; set; }
    public int? SelectedOfferId { get; set; }
    public List<Offer> Offers { get; set; } = [];
}
