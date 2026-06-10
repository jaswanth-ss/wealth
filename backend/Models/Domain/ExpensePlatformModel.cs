using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models.Domain
{
    public class ExpensePlatformModel
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Guid? UserId { get; set; }
        public string? Color { get; set; }
        public bool IsSystem { get; set; }
        public bool IsActive {get; set; } = true;

    }
}