namespace RahilCore.Application.Features.Mobile.Masters.DTOs
{
    public class MobileCustomerDto
    {
        public long Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public long TypeId { get; set; }
        public string? TypeName { get; set; } 
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
    }
}
