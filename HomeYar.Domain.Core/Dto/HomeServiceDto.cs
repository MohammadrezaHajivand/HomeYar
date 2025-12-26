namespace HomeYar.Domain.Core.Dto;

public class HomeServiceDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public decimal BasePrice { get; set; }
    public bool IsActive { get; set; }
    public int CategoryId { get; set; }
}
