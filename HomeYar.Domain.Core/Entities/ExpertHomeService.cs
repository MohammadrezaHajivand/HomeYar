namespace HomeYar.Domain.Core.Entities;

public class ExpertHomeService : BaseClass
{
    public int ExpertId { get; set; }
    public Expert Expert { get; set; }
    public int HomeServiceId { get; set; }
    public HomeServices HomeService { get; set; }
}
