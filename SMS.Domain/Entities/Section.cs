using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Domain.Entities
{
    public class Section : BaseEntity
    {
        [Required, MaxLength(20)]
        public string Name { get; set; } = string.Empty; // A, B, C

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        // NAVIGATION

        public ICollection<ClassRoom> ClassRooms { get; set; } = new List<ClassRoom>();
    }
}
