using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models.DTO
{
    public class ExpensePaymentDTO
    {
        public string? PaymentMethod { get; set; }
        public string? PaymentDetails { get; set; }
    }
}