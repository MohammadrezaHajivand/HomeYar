namespace HomeYar.Domain.Core.Entities;

public class HomeServices : BaseClass
{
    public string Title { get; set; }
    public string Description { get; set; }
    public decimal BasePrice { get; set; }
    public bool IsActive { get; set; } = true;
    public int CategoryId { get; set; }
    public Category Category { get; set; }
    public List<ServiceRequest> ServiceRequests { get; set; } = [];
    public List<ExpertHomeService> ExpertServices { get; set; } = [];
    public List<Comment> comments { get; set; } = [];
}
