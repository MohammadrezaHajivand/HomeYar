namespace HomeYar.Domain.Core.Entities;

public class Comment : BaseClass
{
    public int Rate { get; set; }
    public string Text { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; }
    public int ExpertId { get; set; }
    public Expert Expert { get; set; }
    public int HomeServiceId { get; set; }
    public HomeServices HomeService { get; set; }
}
