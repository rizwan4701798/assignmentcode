using System;
using System.Linq;
using System.Collections;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Alachisoft.NCache.Samples.NorthwindModels;
using Alachisoft.NCache.EntityFrameworkCore;

namespace Alachisoft.NCache.Samples
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                NorthwindContext database = new NorthwindContext();

                SyncApproach(database);

                AsyncApproach(database);

                GetRegionInformationWithTerritories(database);

                Shippers[] shippers = AddShipperToCache(database);

                RemoveShipperFromCache(database, shippers[0]);

                GenerateOrdersReport(database);

                PrintKeysForTerritories();

                PrintKeysForTerritoriesAndRegions();
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception.ToString());
            }
        }

        private static void GenerateOrdersReport(NorthwindContext database)
        {
            DateTime today = DateTime.Today;
            DateTime yesterday = today.AddDays(-1.0);

            var reportQuery = from order in database.Orders
                              where order.OrderDate <= today && order.OrderDate >= yesterday
                              select order;

            Console.WriteLine("\nReport for orders placed today and yesterday,");
            Console.WriteLine("\n{0,-10} {1,-25} {2,-20}", "Order ID", "Order Date", "Ship Name");
            Console.WriteLine("{0,-10} {1,-25} {2,-20}", new string('-', 10), new string('-', 25), new string('-', 20));

            foreach (Orders order in reportQuery)
            {
                PrintOrderDetail(order);
            }
        }

        private static void SyncApproach(NorthwindContext database)
        {
            GetCustomerFromDatabase(database);

            GetCustomerOrders(database);

            GetSupplierInformation(database);

            GetFirstShipperInstance(database);

            GetTotalShippersCount(database);
        }

        private static void AsyncApproach(NorthwindContext database)
        {
            GetCustomerFromDatabaseAsync(database);

            GetCustomerOrdersAsync(database);

            GetSupplierInformationAsync(database);

            GetFirstShipperInstanceAsync(database);

            GetTotalShippersCountAsync(database);
        }

        private static void GetCustomerFromDatabase(NorthwindContext database)
        {
            CachingOptions options = new CachingOptions
            {
                QueryIdentifier = null,
                StoreAs = StoreAs.Collection,
                Priority = Alachisoft.NCache.Runtime.CacheItemPriority.Default
            };
            var customerQuery = (from customerDetail in database.Customers
                                 where customerDetail.CustomerId == "TOMSP"
                                 select customerDetail)
                                 .FromCache(out string cacheKey, options).AsQueryable();
            PrintCustomerDetail(customerQuery);
        }

        private static void GetCustomerOrders(NorthwindContext database)
        {
            CachingOptions options = new CachingOptions
            {
                QueryIdentifier = null,
                StoreAs = StoreAs.Collection,
                Priority = Alachisoft.NCache.Runtime.CacheItemPriority.Default
            };
            var orderQuery = (from customerOrder in database.Orders
                              where customerOrder.Customer.CustomerId == "TOMSP"
                              select customerOrder)
                             .LoadIntoCache(out string cacheKey, options);
            PrintCustomerOrders(orderQuery, "TOMSP");
        }

        private static void GetRegionInformationWithTerritories(NorthwindContext database)
        {
            CachingOptions options = new CachingOptions
            {
                StoreAs = StoreAs.SeparateEntities
            };

            var regionDetails = (from region in database.Region select region)
                                .Include(region => region.Territories)
                                .FromCache(options)
                                .ToList();

            Console.WriteLine("\n{0,-20} {1,-20} {2,-20} {3,-20}", "Region ID", "Region Name", "Territory ID", "Territory Name");
            Console.WriteLine("{0,-20} {1,-20} {2,-20} {3,-20}", new string('-', 20), new string('-', 20), new string('-', 20), new string('-', 20));

            foreach (Region region in regionDetails)
            {
                PrintRegionDetails(region);
            }
        }

        private static void GetSupplierInformation(NorthwindContext database)
        {
            CachingOptions options = new CachingOptions
            {
                StoreAs = StoreAs.Collection
            };
            options.SetAbsoluteExpiration(DateTime.Now.AddHours(1.0));

            var suppliers = (from supplier in database.Suppliers
                             where supplier.SupplierId < 10
                             select supplier)
                             .FromCache(options);

            Console.WriteLine("\n{0,-20} {1,-40} {2,-20} {3,-20}", "Supplier ID", "Company Name", "Phone Number", "Postal Code");
            Console.WriteLine("{0,-20} {1,-40} {2,-20} {3,-20}", new string('-', 20), new string('-', 40), new string('-', 20), new string('-', 20));

            foreach (Suppliers supplier in suppliers)
            {
                PrintSupplierInformation(supplier);
            }

            options.SetSlidingExpiration(new TimeSpan(1, 0, 0));

            var moreSuppliers = (from supplier in database.Suppliers
                                 where supplier.SupplierId >= 10 && supplier.SupplierId <= 20
                                 select supplier)
                                .FromCache(options);

            foreach (Suppliers supplier in moreSuppliers)
            {
                PrintSupplierInformation(supplier);
            }
        }

        private static void GetFirstShipperInstance(NorthwindContext database)
        {
            CachingOptions options = new CachingOptions
            {
                StoreAs = StoreAs.SeparateEntities
            };

            var shipper = database.Shippers.DeferredFirstOrDefault().FromCache(out string cacheKey, options);

            Console.WriteLine($"\nTop-most shipper in database belongs to {shipper.CompanyName} company.");
        }

        private static void GetTotalShippersCount(NorthwindContext database)
        {
            CachingOptions options = new CachingOptions
            {
                StoreAs = StoreAs.Collection
            };

            var count = database.Shippers.DeferredCount().FromCache(out string cacheKey, options);

            Console.WriteLine($"\nDatabase contains information of {count} shippers.");
        }

        private static void GetCustomerFromDatabaseAsync(NorthwindContext database)
        {
            CachingOptions options = new CachingOptions
            {
                QueryIdentifier = null,
                StoreAs = StoreAs.Collection,
                Priority = Alachisoft.NCache.Runtime.CacheItemPriority.Default
            };

            var task = (from customerDetail in database.Customers
                        where customerDetail.CustomerId == "TOMSP"
                        select customerDetail)
                        .FromCacheAsync(options);

            TaskExhaustor(task);
            IQueryable<Customers> result = task.Result.AsQueryable();

            PrintCustomerDetail(result);
        }

        private static void GetCustomerOrdersAsync(NorthwindContext database)
        {
            CachingOptions options = new CachingOptions
            {
                QueryIdentifier = null,
                StoreAs = StoreAs.Collection,
                Priority = Alachisoft.NCache.Runtime.CacheItemPriority.Default
            };

            var task = (from customerOrder in database.Orders
                        where customerOrder.Customer.CustomerId == "TOMSP"
                        select customerOrder)
                        .LoadIntoCacheAsync(options);

            TaskExhaustor(task);

            IQueryable<Orders> result = task.Result.AsQueryable();

            PrintCustomerOrders(result, "TOMSP");
        }

        private static void GetSupplierInformationAsync(NorthwindContext database)
        {
            CachingOptions options = new CachingOptions
            {
                StoreAs = StoreAs.Collection
            };
            options.SetAbsoluteExpiration(DateTime.Now.AddHours(1.0));

            var suppliersTask = (from supplier in database.Suppliers
                                 where supplier.SupplierId < 10
                                 select supplier)
                                .FromCacheAsync(options);

            TaskExhaustor(suppliersTask);

            Console.WriteLine("\n{0,-20} {1,-40} {2,-20} {3,-20}", "Supplier ID", "Company Name", "Phone Number", "Postal Code");
            Console.WriteLine("{0,-20} {1,-40} {2,-20} {3,-20}", new string('-', 20), new string('-', 40), new string('-', 20), new string('-', 20));

            IList<Suppliers> suppliers = suppliersTask.Result.ToList();

            foreach (Suppliers supplier in suppliers)
            {
                PrintSupplierInformation(supplier);
            }

            options.SetSlidingExpiration(new TimeSpan(1, 0, 0));

            var moreSuppliersTask = (from supplier in database.Suppliers
                                     where supplier.SupplierId >= 10 && supplier.SupplierId <= 20
                                     select supplier)
                                    .FromCacheAsync(options);

            TaskExhaustor(moreSuppliersTask);

            IList<Suppliers> moreSuppliers = moreSuppliersTask.Result.ToList();

            foreach (Suppliers supplier in moreSuppliers)
            {
                PrintSupplierInformation(supplier);
            }
        }

        private static void GetFirstShipperInstanceAsync(NorthwindContext database)
        {
            CachingOptions options = new CachingOptions
            {
                StoreAs = StoreAs.Collection
            };

            var task = database.Shippers.DeferredFirstOrDefault().FromCacheAsync(options);

            TaskExhaustor(task);

            Shippers shipper = task.Result;

            Console.WriteLine($"\nTop-most shipper in database belongs to {shipper.CompanyName} company.");
        }

        private static void GetTotalShippersCountAsync(NorthwindContext database)
        {
            CachingOptions options = new CachingOptions
            {
                StoreAs = StoreAs.Collection
            };

            var task = database.Shippers.DeferredCount().FromCacheAsync(options);

            TaskExhaustor(task);

            int count = task.Result;

            Console.WriteLine($"\nDatabase contains information of {count} shippers.");
        }

        private static Shippers[] AddShipperToCache(NorthwindContext database)
        {
            CachingOptions options = new CachingOptions
            {
                StoreAs = StoreAs.SeparateEntities
            };

            Shippers shipperPandaExpress = new Shippers()
            {
                CompanyName = "Panda Express",
                Phone = "(503) 555-1234"
            };
            Shippers shipperTitanic = new Shippers()
            {
                CompanyName = "Titanic",
                Phone = "(503) 555-5678"
            };

            database.Shippers.Add(shipperPandaExpress);
            database.Shippers.Add(shipperTitanic);
            database.SaveChanges();

            string cacheKey;

            var cache = database.GetCache();
            cache.Insert(shipperPandaExpress, out cacheKey, options);

            options.QueryIdentifier = $"{shipperTitanic.GetType().FullName}:{shipperTitanic.CompanyName}";

            cache.Insert(shipperTitanic, out cacheKey, options);

            return new Shippers[] { shipperPandaExpress, shipperTitanic };
        }

        private static void RemoveShipperFromCache(NorthwindContext database, Shippers shipper)
        {
            CachingOptions options = new CachingOptions
            {
                StoreAs = StoreAs.SeparateEntities
            };

            database.Shippers.Remove(shipper);
            database.SaveChanges();

            var cache = database.GetCache();
            cache.Remove(shipper);
        }

        private static void PrintKeysForTerritories()
        {
            using (NorthwindContext database = new NorthwindContext())
            {
                string message = "Keys generated for territory entities,";

                Console.WriteLine($"\n{message}");
                Console.WriteLine(new string('-', message.Length));

                var entities = (from territory in database.Territories
                                select territory)
                               .Take(5);

                IEnumerator<Territories> enumerator = entities.GetEnumerator();

                DefaultKeyGenerator keyGenerator = new DefaultKeyGenerator();

                while (enumerator.MoveNext())
                {
                    Territories entity = enumerator.Current;

                    string keyGenerated = keyGenerator.GetKey(database, entity);

                    Console.WriteLine($"Key : {keyGenerated}");
                }
            }
        }

        private static void PrintKeysForTerritoriesAndRegions()
        {
            using (NorthwindContext database = new NorthwindContext())
            {
                string message = "Keys generated for territory entities with related region entities,";

                Console.WriteLine($"\n{message}");
                Console.WriteLine(new string('-', message.Length));

                var entities = (from territory in database.Territories
                                select territory)
                               .Include(t => t.Region)
                               .Take(5);

                IEnumerator<Territories> enumerator = entities.GetEnumerator();

                DefaultKeyGenerator keyGenerator = new DefaultKeyGenerator();

                while (enumerator.MoveNext())
                {
                    Territories entity = enumerator.Current;

                    string keyGenerated = keyGenerator.GetKey(database, entity);

                    Console.WriteLine($"Key : {keyGenerated}");
                }
            }
        }

        private static void PrintCustomerDetail(IQueryable<Customers> list)
        {
            foreach (Customers customer in list)
            {
                if (customer != null)
                {
                    Console.WriteLine("\nCustomer's Detail");
                    Console.WriteLine("-----------------");

                    Console.WriteLine("Customer ID : " + customer.CustomerId);
                    Console.WriteLine("Name        : " + customer.ContactName);
                    Console.WriteLine("Company     : " + customer.CompanyName);
                    Console.WriteLine("Address     : " + customer.Address);
                }
            }
        }

        private static void PrintCustomerOrders(IEnumerable<Orders> list, string id)
        {
            IEnumerator ie = list.GetEnumerator();
            ie.MoveNext();

            Orders selectedOrder = (Orders)ie.Current;

            if (selectedOrder != null)
            {
                if (selectedOrder.Customer != null)
                {
                    Console.WriteLine("\n" + selectedOrder.Customer.ContactName + "'s Orders");
                }
                else
                {
                    NorthwindContext database = new NorthwindContext();

                    CachingOptions options = new CachingOptions
                    {
                        QueryIdentifier = null,
                        StoreAs = StoreAs.Collection,
                        Priority = Alachisoft.NCache.Runtime.CacheItemPriority.Default
                    };

                    IQueryable<Customers> customerQuery = database.Customers.AsQueryable<Customers>();
                    customerQuery = customerQuery.Where(customer => customer.CustomerId == id)
                                    .FromCache(out string cacheKey, options).AsQueryable();

                    IEnumerator enumerator = customerQuery.GetEnumerator();
                    enumerator.MoveNext();

                    Customers cust = (Customers)enumerator.Current;

                    Console.WriteLine("\n" + cust.CustomerId + "'s Orders");
                }
                Console.WriteLine("------------------------");
                Console.WriteLine(" {0,-10} {1,-25} {2,-20}", "Order ID", "Order Date", "Ship Name");
                Console.WriteLine(" {0,-10} {1,-25} {2,-20}", "--------", "-----------", "---------");

                PrintOrderDetail(selectedOrder);
            }

            while (ie.MoveNext())
            {
                if (ie.Current != null)
                {
                    PrintOrderDetail((Orders)ie.Current);
                }
            }
        }

        private static void PrintOrderDetail(Orders order)
        {
            if (order != null)
                Console.WriteLine(" {0,-10} {1,-25} {2,-20}", order.OrderId, order.OrderDate.ToString(), order.ShipName);
        }

        private static void PrintProductDetails(Products product)
        {
            if (product != null)
            {
                Console.WriteLine("{0, -20} {1, -50} {2, -20}", product.ProductId, product.ProductName, product.QuantityPerUnit);
            }
        }

        private static void PrintSupplierInformation(Suppliers supplier)
        {
            if (supplier != null)
            {
                Console.WriteLine("{0,-20} {1,-40} {2,-20} {3,-20}", supplier.SupplierId, supplier.CompanyName, supplier.Phone, supplier.PostalCode);
            }
        }

        private static void PrintRegionDetails(Region region)
        {
            if (region != null)
            {
                Console.WriteLine("{0,-20} {1,-20}", region.RegionId, region.RegionDescription.Trim());

                foreach (Territories territory in region.Territories)
                {
                    Console.WriteLine("{0,-20} {1,-20} {2,-20} {3,-20}", string.Empty, string.Empty, territory.TerritoryId, territory.TerritoryDescription);
                }
            }
        }

        private static void TaskExhaustor<T>(Task<T> task)
        {
            task.Wait();
        }
    }
}
