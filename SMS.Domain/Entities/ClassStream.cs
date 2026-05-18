using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Domain.Entities
{
    public class ClassStream : BaseEntity
    {
        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty; // Science, Commerce

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        // NAVIGATION

        public ICollection<ClassRoom> ClassRooms { get; set; } = new List<ClassRoom>();
    }
}
