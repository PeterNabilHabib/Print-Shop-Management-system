using Natee.Models;
using Natee.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Natee.Services
{
    internal class AddServicesToCustomerService
    {
        public static void AddNewServicesToCustomer(CustomersPricesServicesViewModel c)
        {
            using (var context = new NateeDbContext())
            {
                var customer = context.Customers.Find(c.CustomersID);
                if (customer != null)
                {
                    var service = context.Services.Find(c.ServiceID);
                    if (service != null)
                    {
                        var customerService = new CustomerPrice
                        {
                            CustomerId = c.CustomersID,
                            ServiceId = c.ServiceID,
                            CustomPrice = c.ServicePrice,

                        };
                        context.CustomerPrices.Add(customerService);
                        context.SaveChanges();
                    }
                }
            }

        }
        public static void UpdateCustomerServicePrice(CustomersPricesServicesViewModel c)
        {
            using (var context = new NateeDbContext())
            {
                var customerService = context.CustomerPrices.FirstOrDefault(cs => cs.CustomerId == c.CustomersID && cs.ServiceId == c.ServiceID);
                if (customerService != null)
                {
                    customerService.CustomPrice = c.ServicePrice;
                    context.SaveChanges();
                }
            }
        }
        public static void DeleteCustomerService(CustomersPricesServicesViewModel c)
        {
            using (var context = new NateeDbContext())
            {
                var customerService = context.CustomerPrices.FirstOrDefault(cs => cs.CustomerId == c.CustomersID && cs.ServiceId == c.ServiceID); if (customerService != null)
                {
                    context.CustomerPrices.Remove(customerService); context.SaveChanges();
                }
            }
        }
    }
}
