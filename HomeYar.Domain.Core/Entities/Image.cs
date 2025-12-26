namespace HomeYar.Domain.Core.Entities;
public class Image : BaseClass
{
    public string ImagesPath { get; set; }
    public int ServiceRequestId { get; set; }
    public ServiceRequest ServiceRequest { get; set; }

}

