namespace HomeYar.Domain.Core.Entities;

public class City : BaseClass
{
    public string CityName { get; set; }
    public List<Customer> Customers { get; set; } = [];
    public List<Expert> Experts { get; set; } = [];
}
