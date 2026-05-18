namespace SMS.Application.DTOs
{
    public class TransportRouteDto
    {
        public Guid Id { get; set; }
        public string RouteName { get; set; } = string.Empty;
        public decimal MonthlyCharge { get; set; }
    }
}