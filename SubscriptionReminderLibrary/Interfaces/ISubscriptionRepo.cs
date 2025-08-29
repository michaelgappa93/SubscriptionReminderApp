using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubscriptionReminderLibrary.Models;

namespace SubscriptionReminderLibrary.Interfaces
{
    public interface ISubscriptionRepo
    {
        void AddSubscription(SubscriptionModel subscription);
        void DeactivateSubscription(string id);
        List<SubscriptionModel> GetAllSubscriptions();
        List<SubscriptionModel> FindSubscriptionsDueThisMonth();
    }
}
