namespace SMS.Application.DTOs
{
    public class StudentTransportDto
    {
        public Guid Id { get; set; }

        public Guid StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;

        public Guid TransportRouteId { get; set; }
        public string RouteName { get; set; } = string.Empty;

        public decimal MonthlyFee { get; set; }

        public bool IsActive { get; set; }
    }
}