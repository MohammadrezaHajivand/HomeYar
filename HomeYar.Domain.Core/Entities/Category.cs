namespace HomeYar.Domain.Core.Entities;

public class Category : BaseClass
{
    public string Title { get; set; }
    public string ImagePath { get; set; }
    public List<HomeServices> HomeServices { get; set; } = [];
}
