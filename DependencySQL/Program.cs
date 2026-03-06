
using Alachisoft.NCache.Client;
using Alachisoft.NCache.Runtime.Dependencies;
using Alachisoft.NCache.Sample.Data;
using System.Data;
using System.Data.SqlClient;

string cacheName = "ctPartitionedReplicaCache";


ICache cache = CacheManager.GetCache(cacheName);
Console.WriteLine("Cache connected successfully.");
//string connStr = "Server=RIZWAN-FAROOQ\\SQLEXPRESS; Database=Northwind; User Id=diyatech; Password=4Islamabad;";

string connStr = "Server=RIZWAN-FAROOQ\\SQLEXPRESS;Database=Northwind;Trusted_Connection=True;TrustServerCertificate=True;";


using (SqlConnection conn = new SqlConnection(connStr))
{
    conn.Open();
    Console.WriteLine("Connection successful!");
}



int productId = 1;
Product product = LoadProductFromDatabase(productId);

string queryText = String.Format("SELECT ProductID, ProductName, QuantityPerUnit, UnitPrice FROM dbo.PRODUCTS WHERE PRODUCTID = {0}", productId);

CacheDependency sqlServerDependency = new SqlCacheDependency(connStr, queryText);

CacheItem cacheItem = new CacheItem(product);
cacheItem.Dependency = sqlServerDependency;

string cacheKey = GenerateCacheKey(product);
cache.Add(cacheKey, cacheItem);

string cacheKey1 = GenerateCacheKey(product);
product = cache.Get<Product>(cacheKey1);

if (product != null)
{
    Console.WriteLine("Product fetched from cache:");
}
else
{
    Console.WriteLine("Product not found in cache");
}


Console.WriteLine("Press any key to update record in database; this will invalidate data in cache");
Console.ReadKey();

product.UnitPrice += 10;


UpdateProductsInDatabase(product);

product = cache.Get<Product>(cacheKey);

if (product != null)
{
    Console.WriteLine("SQL Server dependency did not work as expected. " + "Check your connection string and sql command syntax.");
}
else
{
    Console.WriteLine("product object removed from cache due to sql dependency.");
}


Console.ReadLine();

string GenerateCacheKey(Product product)
{
    string cacheKey = "Product#" + product.ProductID;
    return cacheKey;
}

int UpdateProductsInDatabase(Product product)
{
    int rowsEffected = 0;
    string queryText = string.Format("UPDATE Products SET UnitPrice= {0} WHERE PRODUCTID = {1}", product.UnitPrice, product.ProductID);


    using (SqlConnection sqlConnection = new SqlConnection(connStr))
    {
        SqlCommand cmd = new SqlCommand();

        cmd.CommandText = queryText;
        cmd.CommandType = CommandType.Text;
        cmd.Connection = sqlConnection;

        sqlConnection.Open();

        rowsEffected = cmd.ExecuteNonQuery();

    }

    return rowsEffected;
}

IList<object> ExecuteQuery<T>(string Query)
{
    IList<object> Data;

    using (SqlConnection myConnection = new SqlConnection(connStr))
    {
        SqlCommand oCmd = new SqlCommand(Query, myConnection);

        myConnection.Open();

        using (var reader = oCmd.ExecuteReader())
        {
            Data = GetData<T>(reader);
        }

        myConnection.Close();
    }

    return Data;
}

IList<object> GetData<T>(SqlDataReader sqlDataReader)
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

Product LoadProductFromDatabase(int productId)
{
    string queryText = String.Format("SELECT ProductID, ProductName, QuantityPerUnit, UnitPrice FROM dbo.PRODUCTS WHERE PRODUCTID = {0}", productId);

    Product product = null;

    using (SqlConnection sqlConnection = new SqlConnection(connStr))
    {
        SqlCommand cmd = new SqlCommand();
        SqlDataReader reader = null;

        cmd.CommandText = queryText;
        cmd.CommandType = CommandType.Text;
        cmd.Connection = sqlConnection;

        sqlConnection.Open();

        try
        {
            reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                product = new Product();
                product.ProductID = (int)reader["ProductID"];
                product.ProductName = reader["ProductName"] as String;
                product.QuantityPerUnit = reader["QuantityPerUnit"] as String;
                product.UnitPrice = (Decimal)reader["UnitPrice"];

                break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(String.Format("An error occured while fetching product. Error {0} ", ex));
        }
        finally
        {
            if (reader != null)
                reader.Close();
        }
    }

    return product;
}