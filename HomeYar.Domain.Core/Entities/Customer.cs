namespace HomeYar.Domain.Core.Entities;

public class Customer:BaseClass
{
    public int UserId { get; set; }
    public string? Address { get; set; }
    public string? ImagePath { get; set; }
    public ApplicationUser User { get; set; }
    public decimal? Wallet { get; set; }
    public List<ServiceRequest> ServiceRequests { get; set; } = [];
    public List<Comment> comments { get; set; } = [];
    public int? CityId { get; set; }
    public City? City { get; set; }
}


