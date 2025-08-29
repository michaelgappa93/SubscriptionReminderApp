using FluentAssertions;
using SubscriptionReminderLibrary.Interfaces;
using SubscriptionReminderLibrary.Models;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Linq;
namespace SubscriptionReminder.Test
{
    public class SubscriptionReminderTests
    {
        [Fact]
        public void DeactivateSubscriptionShouldSetIsActiveToFalse()
        {
            //Arrange
            ISubscriptionRepo repo = new InMemorySubscriptionRepo();
            SubscriptionModel subscription = new SubscriptionModel
            {
                Id = "1",
                Name = "Netflix",
                Amount = 15.99m,
                NextChargeDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 25),
                IsActive = true
            };
            //Act
            repo.DeactivateSubscription(subscription.Id);
            IEnumerable<SubscriptionModel> expected = new List<SubscriptionModel>
            {
                    new SubscriptionModel
                    {
                        Id = "1",
                        Name = "Netflix",
                        Amount = 15.99m,
                        NextChargeDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 25),
                        IsActive = false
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
            IEnumerable<SubscriptionModel> actual = repo.GetAllSubscriptions();
            //Assert
            actual.Should().BeEquivalentTo(expected);
        }

        [Fact]
        public void AddSubscriptionShouldAddSubscription()
        {
            //Arrange
            ISubscriptionRepo repo = new InMemorySubscriptionRepo();
            SubscriptionModel subscription = new SubscriptionModel
            {
                Id = "4",
                Name = "Disney+",
                Amount = 7.99m,
                NextChargeDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, 15),
                IsActive = true
            };
            //Act
            repo.AddSubscription(subscription);
            IEnumerable<SubscriptionModel> expected = new List<SubscriptionModel>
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
                    },
                    new SubscriptionModel 
                    {
                        Id = "4",
                        Name = "Disney+",
                        Amount = 7.99m,
                        NextChargeDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, 15),
                        IsActive = true
                    }
            };
            IEnumerable<SubscriptionModel> actual = repo.GetAllSubscriptions();
            //Assert
            actual.Should().BeEquivalentTo(expected);
        }

        [Fact]
        public void FindSubscriptionsDueThisMonthShouldReturnSubscription()
        {
            //Arrange
            ISubscriptionRepo repo = new InMemorySubscriptionRepo();
            //Act
            IEnumerable<SubscriptionModel> actual = repo.FindSubscriptionsDueThisMonth();
            //Assert
            IEnumerable<SubscriptionModel> expected = new List<SubscriptionModel>
            {
                new SubscriptionModel
                {
                    Id = "1",
                    Name = "Netflix",
                    Amount = 15.99m,
                    NextChargeDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 25),
                    IsActive = true
                }
            };
            actual.Should().BeEquivalentTo(expected);
        }
    }
}