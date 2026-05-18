using System;

namespace SMS.Domain.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; } = false;
        public string CreatedBy { get; set; } // For audit
        public string UpdatedBy { get; set; } // For audit
        public byte[] RowVersion { get; set; } // For optimistic concurrency
    }
}
