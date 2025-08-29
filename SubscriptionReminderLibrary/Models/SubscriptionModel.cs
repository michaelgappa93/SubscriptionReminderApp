using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionReminderLibrary.Models
{
    public class SubscriptionModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public DateTime Cadence { get; set; }
        public DateTime NextChargeDate { get; set; }
        public bool IsActive { get; set; }
    }
}
