
using Alachisoft.NCache.Client;
using Alachisoft.NCache.Runtime.CacheLoader;
using Alachisoft.NCache.Sample.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace LoaderAndRefresher
{
    public class LoaderRefresher : ICacheLoader
    {
        private static ICache? _cache;
        private string? _connectionString;

        public void Init(IDictionary<string, string> parameters, string cacheName)
        {
            try
            {
                if (parameters != null && parameters.Count > 0)
                    _connectionString = parameters.ContainsKey("ConnectionString")
                        ? parameters["ConnectionString"] as string : string.Empty;

                _cache = CacheManager.GetCache(cacheName);
                LoaderLogger.Log($"LoaderRefresher initialized for cache: {cacheName}. ConnectionString present: {!string.IsNullOrEmpty(_connectionString)}");
            }
            catch (Exception ex)
            {
                LoaderLogger.LogError("Error in Init", ex);
                throw;
            }
        }

        public object LoadDatasetOnStartup(string dataSet)
        {
            LoaderLogger.Log($"LoadDatasetOnStartup called for: {dataSet}");
            IList<object>? dataset = null;

            switch (dataSet.ToLower())
            {
                case "products":
                    dataset = GetProducts();
                    break;
                case "suppliers":
                    dataset = GetSuppliers();
                    break;
            }

            if (dataset != null)
            {
                IDictionary<string, CacheItem> cacheData = GetCacheItemDictionary(dataset);
                _cache?.InsertBulk(cacheData);
                LoaderLogger.Log($"Loaded {dataset.Count} items for {dataSet}");
            }

            object userContext = DateTime.Now;
            return userContext;
        }

        public object RefreshDataset(string dataSet, object userContext)
        {
            LoaderLogger.Log($"RefreshDataset called for: {dataSet}");
            DateTime? lastRefreshTime;

            switch (dataSet.ToLower())
            {
                case "products":
                    lastRefreshTime = userContext as DateTime?;
                    var productsNeedToRefresh = FetchUpdatedProducts(lastRefreshTime);
                    LoaderLogger.Log($"Found {productsNeedToRefresh?.Count ?? 0} products to refresh.");
                    foreach (var obj in productsNeedToRefresh)
                    {
                        var product = obj as Product;
                        if (product == null) continue;

                        string key = $"ProductId:{product.ProductID}";
                        CacheItem cacheItem = new CacheItem(product);
                        _cache?.Insert(key, cacheItem);
                    }
                    break;
                case "suppliers":
                    lastRefreshTime = userContext as DateTime?;
                    var suppliersNeedToRefresh = FetchUpdatedSuppliers(lastRefreshTime);
                    LoaderLogger.Log($"Found {suppliersNeedToRefresh?.Count ?? 0} suppliers to refresh.");
                    foreach (var obj in suppliersNeedToRefresh)
                    {
                        var supplier = obj as Supplier;
                        if (supplier == null) continue;
                        string key = $"SupplierId:{supplier.SupplierID}";
                        CacheItem cacheItem = new CacheItem(supplier);
                        _cache?.Insert(key, cacheItem);
                    }
                    break;
                default:
                    lastRefreshTime = null;
                    break;
            }

            userContext = DateTime.Now;
            return userContext;
        }

        public IDictionary<string, RefreshPreference> GetDatasetsToRefresh(IDictionary<string, object> userContexts)
        {
            IDictionary<string, RefreshPreference> datasetsNeedToRefresh = new Dictionary<string, RefreshPreference>();

            DateTime? lastRefreshTime;
            bool datasetHasUpdated;

            foreach (var dataSet in userContexts.Keys)
            {
                switch (dataSet.ToLower())
                {
                    case "products":
                        lastRefreshTime = userContexts[dataSet] as DateTime?;
                        datasetHasUpdated = IsProductUpdated(dataSet, lastRefreshTime);
                        if (datasetHasUpdated)
                        {
                            datasetsNeedToRefresh.Add(dataSet, RefreshPreference.RefreshNow);
                        }
                        break;
                    case "suppliers":
                        lastRefreshTime = userContexts[dataSet] as DateTime?;
                        datasetHasUpdated = IsSupplierUpdated(dataSet, lastRefreshTime);
                        if (datasetHasUpdated)
                        {
                            datasetsNeedToRefresh.Add(dataSet, RefreshPreference.RefreshNow);
                        }
                        break;
                    default:
                        lastRefreshTime = null;
                        break;
                }
            }

            return datasetsNeedToRefresh;
        }

        public void Dispose()
        {
            _cache?.Dispose();
        }

        public IDictionary<string, CacheItem> GetCacheItemDictionary(IList<object> values)
        {
            IDictionary<string, CacheItem> items = new Dictionary<string, CacheItem>();

            CacheItem? cacheItem = null;
            for (int i = 0; i < values.Count; i++)
            {
                cacheItem = new CacheItem(values[i]);

                string key = values[i].GetType() == typeof(Product) ? $"ProductId:{(values[i] as Product).ProductID}"
                    : $"SupplierId:{(values[i] as Supplier).SupplierID}";

                items.Add(key, cacheItem);
            }

            return items;
        }

        private IList<object> GetProducts()
        {
            string query = "select * from Products where UnitsInStock > 0";

            var data = ExecuteQuery<Product>(query);

            return data;
        }

        private IList<object> GetSuppliers()
        {
            string query = "select * from Suppliers";

            var data = ExecuteQuery<Supplier>(query);

            return data;
        }

        private bool IsProductUpdated(string dataSet, object dateTime)
        {
            bool result = false;
            string query = $"select count(*) from dbo.Products where LastModify > '{dateTime as DateTime?}'";
            result = ExecuteAggregateQuery(query) > 0;

            return result;
        }

        private bool IsSupplierUpdated(string dataSet, object dateTime)
        {
            bool result = false;
            string query = $"select count(*) from dbo.Suppliers where LastModify > '{dateTime as DateTime?}'";
            result = ExecuteAggregateQuery(query) > 0;

            return result;
        }

        private IList<object> FetchUpdatedProducts(object dateTime)
        {
            string query = $"select * from dbo.Products where LastModify > '{dateTime as DateTime?}'";

            var data = ExecuteQuery<Product>(query);

            return data;
        }

        private IList<object> FetchUpdatedSuppliers(object dateTime) 
        {
            string query = $"select * from dbo.Suppliers where LastModify > '{dateTime as DateTime?}'";

            var data = ExecuteQuery<Supplier>(query);

            return data;
        }

        private int ExecuteAggregateQuery(string Query)
        {
            int result = 0;
            try
            {
                using (SqlConnection myConnection = new SqlConnection(_connectionString))
                {
                    SqlCommand oCmd = new SqlCommand(Query, myConnection);
                    myConnection.Open();
                    using (var reader = oCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result = Convert.ToInt32(reader[0]);
                        }
                    }
                    myConnection.Close();
                }
            }
            catch (Exception ex)
            {
                LoaderLogger.LogError($"Error in ExecuteAggregateQuery. Query: {Query}", ex);
                throw;
            }

            return result;
        }

        private IList<object> ExecuteQuery<T>(string Query)
        {
            IList<object> Data;
            try
            {
                using (SqlConnection myConnection = new SqlConnection(_connectionString))
                {
                    SqlCommand oCmd = new SqlCommand(Query, myConnection);
                    myConnection.Open();
                    using (var reader = oCmd.ExecuteReader())
                    {
                        Data = GetData<T>(reader);
                    }
                    myConnection.Close();
                }
            }
            catch (Exception ex)
            {
                LoaderLogger.LogError($"Error in ExecuteQuery. Query: {Query}", ex);
                throw;
            }

            return Data;
        }

        private IList<object> GetData<T>(SqlDataReader sqlDataReader)
        {
            IList<object> dataList = new List<object>();

            while (sqlDataReader.Read())
            {
                if (typeof(T) == typeof(Supplier))
                {
                    Supplier supplier = new Supplier()
                    {
                        SupplierID = Convert.ToInt32(sqlDataReader["SupplierID"]),
                        CompanyName = sqlDataReader["CompanyName"].ToString(),
                        ContactName = sqlDataReader["ContactName"].ToString(),
                        Address = sqlDataReader["Address"].ToString()
                    };

                    dataList.Add(supplier);
                }

                if (typeof(T) == typeof(Product))
                {
                    Product product = new Product()
                    {
                        ProductName = sqlDataReader["ProductName"].ToString(),
                        ProductID = Convert.ToInt32(sqlDataReader["ProductID"]),
                        UnitsAvailable = Convert.ToInt32(sqlDataReader["UnitsInStock"]),
                        UnitPrice = Convert.ToInt32(sqlDataReader["UnitPrice"])
                    };

                    dataList.Add(product);
                }
            }
            return dataList;
        }
    }
}