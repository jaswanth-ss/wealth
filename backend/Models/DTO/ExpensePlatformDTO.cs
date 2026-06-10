using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models.DTO
{
    public class ExpensePlatformDTO
    {
        public Guid Id {get; set; }
        public string? Name { get; set; }
        public string? Color { get; set; }
        public bool isSystem {get; set; } = true;
    }
}