namespace SMS.Application.DTOs.Fee
{
    public class FeeTypeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsOptional { get; set; }
    }
}