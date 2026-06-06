using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models.Domain
{
    public class ExpensePaymentModel
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? PaymentMethod { get; set; }
        public string? PaymentDetails { get; set; }
    }
}