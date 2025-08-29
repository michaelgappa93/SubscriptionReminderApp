using SubscriptionReminderLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionReminderLibrary.Models
{
    public class InMemorySubscriptionRepo : ISubscriptionRepo
    {
        
        public List<SubscriptionModel> _subscriptions = new List<SubscriptionModel>
        {
                    new SubscriptionModel
                    {
                        Id = "1",
                        Name = "Netflix",
                        Amount = 15.99m,
                        NextChargeDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 25),
                        IsActive = true
                    },
                    new SubscriptionModel
                    {
                        Id = "2",
                        Name = "Spotify",
                        Amount = 9.99m,
                        NextChargeDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, 10),
                        IsActive = true
                    },
                    new SubscriptionModel
                    {
                        Id = "3",
                        Name = "Hulu",
                        Amount = 12.99m,
                        NextChargeDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 5),
                        IsActive = false
                    }
        };
        

        public void AddSubscription(SubscriptionModel subscription)
        {
            _subscriptions.Add(subscription);
        }

        public void DeactivateSubscription(string id)
        {
            SubscriptionModel subscription = _subscriptions.FirstOrDefault(s => s.Id == id);
            subscription.IsActive = false;
        }

        public List<SubscriptionModel> FindSubscriptionsDueThisMonth()
        {
            List<SubscriptionModel> findSubscriptions = new List<SubscriptionModel>();

            foreach (SubscriptionModel subscription in _subscriptions)
            {
                if (subscription.NextChargeDate.Month == DateTime.Now.Month && subscription.IsActive)
                {
                    findSubscriptions.Add(subscription);
                }
            }
            return findSubscriptions;
        }

        public List<SubscriptionModel> GetAllSubscriptions()
        {
            return _subscriptions;
        }
    }
}
