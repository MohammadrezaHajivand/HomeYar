

namespace HomeYar.Domain.Core.Entities;

public class Expert : BaseClass
{
    public int UserId { get; set; }
    public ApplicationUser User { get; set; }
    public string? Bio { get; set; }
    public string? ImagePath { get; set; }
    public decimal? Wallet { get; set; }
    public List<Offer> Offers { get; set; } = [];
    public List<ExpertHomeService> ExpertHomeServices { get; set; } = [];
    public List<Comment> Comments { get; set; } = [];
    public int? CityId { get; set; }
    public City? City { get; set; }
}


