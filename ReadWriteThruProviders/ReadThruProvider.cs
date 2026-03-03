


using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Alachisoft.NCache.Runtime.Caching;
using Alachisoft.NCache.Runtime.DatasourceProviders;
using Alachisoft.NCache.Sample.Data;


namespace Alachisoft.NCache.Samples.BackingSource
{
    public class SqlReadThruProvider : IReadThruProvider
    {
        
        private string? _connectionString;

       public void Init(IDictionary parameters, string cacheName)
        {
            try
            {
                if (parameters == null)
                    throw new ArgumentNullException(nameof(parameters));

                object? connString = parameters["ConnectionString"];
                _connectionString = connString?.ToString() ??
                    throw new ArgumentException("Connection string not provided in parameters.");

                ProviderLogger.Log($"SqlReadThruProvider initialized for cache: {cacheName}");
            }
            catch (Exception ex)
            {
                ProviderLogger.LogError($"Error initializing SqlReadThruProvider", ex);
                throw;
            }
        }

               public void Dispose()
        {
            _connectionString = null;
        }

        public ProviderCacheItem LoadFromSource(string key)
        {
            ProviderLogger.Log($"LoadFromSource (Single) called for key: {key}");
            var customer = LoadCustomer(key);
            if (customer == null)
                return null;

          
            var cacheItem = new ProviderCacheItem(customer)
            {
                ResyncOptions = { ResyncOnExpiration = true }
            };

         
            return cacheItem;
        }

        public IDictionary<string, ProviderCacheItem> LoadFromSource(ICollection<string> keys)
        {
            ProviderLogger.Log($"LoadFromSource (Bulk) called for {keys?.Count ?? 0} keys.");
            var providerItems = new Dictionary<string, ProviderCacheItem>();

            foreach (string key in keys)
            {
                var data = LoadCustomer(key);
                var item = new ProviderCacheItem(data)
                {
                    Expiration = new Expiration(ExpirationType.DefaultAbsolute),
                    Group = "customers"
                };

                providerItems[key] = item;
            }

            return providerItems;
        }


        public ProviderDataTypeItem<IEnumerable>? LoadDataTypeFromSource(string key, DistributedDataType dataType)
        {
            ProviderDataTypeItem<IEnumerable>? providerItem = null;

            switch (dataType)
            {
                case DistributedDataType.Counter:
                    providerItem = new ProviderDataTypeItem<IEnumerable>(GetCustomerCountByCompanyName(key));
                    break;

                case DistributedDataType.Dictionary:
                    var customers = LoadCustomersByCity(key);
                    if (customers == null)
                        return null;

                    var dict = new Dictionary<string, Customer>();
                    foreach (var c in customers)
                    {
                        if (c?.CustomerID != null)
                            dict[c.CustomerID] = c;
                    }

                    providerItem = new ProviderDataTypeItem<IEnumerable>((IEnumerable)dict);
                    break;

                case DistributedDataType.List:
                    providerItem = new ProviderDataTypeItem<IEnumerable>(LoadCustomersFromCountry(key));
                    break;

                case DistributedDataType.Queue:
                    var data = LoadCustomerQueue();
                    if (data == null || !data.Any())
                        return null;

                    providerItem = new ProviderDataTypeItem<IEnumerable>((IEnumerable)data);
                    break;

                case DistributedDataType.Set:
                    {
                        string customerId = key;

                        const string prefix = "OrdersSet:";

                        if (customerId.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                            customerId = customerId.Substring(prefix.Length);

                        var orderIds = LoadOrderIDsByCustomer(customerId);
                        if (orderIds == null)
                            return null;

                        ISet<object> hashSet = new HashSet<object>(orderIds);
                        providerItem = new ProviderDataTypeItem<IEnumerable>((IEnumerable)hashSet);
                        break;
                    }

            }

            return providerItem;
        }

        private Customer? LoadCustomer(string customerId)
        {
            const string query = "SELECT CustomerID, CompanyName, ContactName, City, Country FROM Customers WHERE CustomerID = @CustomerID";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CustomerID", customerId);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Customer
                {
                    CustomerID = reader["CustomerID"].ToString(),
                    CompanyName = reader["CompanyName"].ToString(),
                    ContactName = reader["ContactName"].ToString(),
                    City = reader["City"].ToString(),
                    Country = reader["Country"].ToString()
                };
            }
            conn.Close();

            return null;
        }

        private IEnumerable<Customer> LoadCustomersByCity(string city)
        {
            const string query = "SELECT CustomerID, CompanyName, ContactName, City, Country FROM Customers WHERE City = @City";

            var customers = new List<Customer>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@City", city);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                customers.Add(new Customer
                {
                    CustomerID = reader["CustomerID"].ToString(),
                    CompanyName = reader["CompanyName"].ToString(),
                    ContactName = reader["ContactName"].ToString(),
                    City = reader["City"].ToString(),
                    Country = reader["Country"].ToString()
                });
            }
            conn.Close();

            return customers;
        }

        private IEnumerable<object> LoadCustomersFromCountry(string country)
        {
            const string query = "SELECT CustomerID, CompanyName FROM Customers WHERE Country = @Country";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Country", country);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            List<object> customers = new List<object>();

            while (reader.Read())
            {
                customers.Add(new Customer
                {
                    CustomerID = reader["CustomerID"].ToString(),
                    CompanyName = reader["CompanyName"].ToString()
                });
            }

            conn.Close();

            return customers;
        }

        private IEnumerable<object> LoadCustomersByOrder(string orderId)
        {
            const string query = "SELECT c.CustomerID, c.CompanyName FROM Customers c " +
                                 "INNER JOIN Orders o ON c.CustomerID = o.CustomerID " +
                                 "WHERE o.OrderID = @OrderID";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@OrderID", orderId);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            List<object> customers = new List<object>();

            while (reader.Read())
            {
                customers.Add(new Customer
                {
                    CustomerID = reader["CustomerID"].ToString(),
                    CompanyName = reader["CompanyName"].ToString()
                });
            }

            conn.Close();

            return customers;
        }


        private IEnumerable<object> LoadOrderIDsByCustomer(string customerId)
        {
            const string query = "SELECT OrderID FROM Orders WHERE CustomerID = @CustomerID";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@CustomerID", customerId);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            List<object> orderIds = new List<object>();

            while (reader.Read())
            {
                orderIds.Add(reader["OrderID"]);
            }
            conn.Close();

            return orderIds;
        }

        private long GetCustomerCountByCompanyName(string companyName)
        {
            const string query = "SELECT COUNT(*) FROM Customers WHERE CompanyName = @CompanyName";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@CompanyName", companyName);

            conn.Open();

            var result = Convert.ToInt64(cmd.ExecuteScalar());

            conn.Close();

            return result;
        }

        private IEnumerable<object> LoadCustomerQueue()
        {
            const string query = "SELECT TOP 10 CustomerID, CompanyName, ContactName, City, Country FROM Customers ORDER BY CustomerID";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            List<Customer> customers = new List<Customer>();

            while (reader.Read())
            {
                customers.Add(new Customer
                {
                    CustomerID = reader["CustomerID"].ToString(),
                    CompanyName = reader["CompanyName"].ToString(),
                    ContactName = reader["ContactName"].ToString(),
                    City = reader["City"].ToString(),
                    Country = reader["Country"].ToString()
                });
            }

            conn.Close();

            return customers;
        }
    }
}
