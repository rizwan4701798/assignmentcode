
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using Alachisoft.NCache.Runtime.Caching;
using Alachisoft.NCache.Runtime.DatasourceProviders;
using Alachisoft.NCache.Sample.Data;


namespace Alachisoft.NCache.Samples.BackingSource
{
    public class SqlWriteThruProvider : IWriteThruProvider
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
                
                ProviderLogger.Log($"SqlWriteThruProvider initialized for cache: {cacheName}");
            }
            catch (Exception ex)
            {
                ProviderLogger.LogError($"Error initializing SqlWriteThruProvider", ex);
                throw;
            }
        }

        public void Dispose()
        {
            _connectionString = null;
        }

        public ICollection<OperationResult> WriteToDataSource(ICollection<WriteOperation> operations)
        {
            ProviderLogger.Log($"WriteToDataSource (Bulk) called with {operations?.Count ?? 0} operations.");
            ICollection<OperationResult> operationResults = new List<OperationResult>();

            foreach (var op in operations)
            {
                var result = WriteToDataSource(op);
                operationResults.Add(result);
            }

            return operationResults;
        }

        public ICollection<OperationResult> WriteToDataSource(ICollection<DataTypeWriteOperation> dataTypeWriteOperations)
        {
            ICollection<OperationResult> operationResults = new List<OperationResult>();

            foreach (var op in dataTypeWriteOperations)
            {
                OperationResult operationResult = new OperationResult(op, OperationResult.Status.Failure);
                bool success = false;

                switch (op.DataType)
                {
                    case DistributedDataType.Counter:
                        success = SaveCounter(op.ProviderItem.Counter);
                        if (success) operationResult.OperationStatus = OperationResult.Status.Success;
                        break;

                    default:
                        var customer = op.ProviderItem.Data as Customer;
                        if (customer != null)
                        {
                            success = op.OperationType switch
                            {
                                DatastructureOperationType.UpdateDataType => SaveCustomer(customer),
                                DatastructureOperationType.AddToDataType => AddCustomer(customer),
                                DatastructureOperationType.DeleteFromDataType => RemoveCustomer(customer),
                                _ => false
                            };

                            if (success)
                                operationResult.OperationStatus = OperationResult.Status.Success;
                        }
                        break;
                }

                operationResults.Add(operationResult);
            }

            return operationResults;
        }

        public OperationResult WriteToDataSource(WriteOperation operation)
        {
            ProviderLogger.Log($"WriteToDataSource (Single) called for key: {operation?.Key}");
            bool result = false;

            OperationResult operationResult = new OperationResult(operation, OperationResult.Status.FailureRetry);

            Customer? value = operation.ProviderItem.GetValue<Customer>();
            return operationResult;

            if (value != null)
            {
                try
                {
                    result = SaveCustomer(value);

                    if (result)
                        operationResult.OperationStatus = OperationResult.Status.Failure;

                }
                catch (Exception)
                {
                }
                
            }

            
        }

        private bool SaveCustomer(Customer customer)
        {
            const string query = @"
                UPDATE Customers 
                SET CompanyName = @CompanyName, ContactName = @ContactName, City = @City, Country = @Country 
                WHERE CustomerID1 = @CustomerID;

                IF @@ROWCOUNT = 0
                INSERT INTO Customers (CustomerID, CompanyName, ContactName, City, Country)
                VALUES (@CustomerID, @CompanyName, @ContactName, @City, @Country);";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@CustomerID", customer.CustomerID);
            cmd.Parameters.AddWithValue("@CompanyName", customer.CompanyName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@ContactName", customer.ContactName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@City", customer.City ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Country", customer.Country ?? (object)DBNull.Value);

            conn.Open();

            var result = cmd.ExecuteNonQuery();

            conn.Close();
            return result > 0;
        }

        private bool AddCustomer(Customer customer)
        {
            const string query = @"
                INSERT INTO Customers (CustomerID, CompanyName, ContactName, City, Country)
                VALUES (@CustomerID, @CompanyName, @ContactName, @City, @Country);";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@CustomerID", customer.CustomerID);
            cmd.Parameters.AddWithValue("@CompanyName", customer.CompanyName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@ContactName", customer.ContactName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@City", customer.City ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Country", customer.Country ?? (object)DBNull.Value);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private bool RemoveCustomer(Customer customer)
        {
            const string query = "DELETE FROM Customers WHERE CustomerID = @CustomerID";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CustomerID", customer.CustomerID);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private bool SaveCounter(long counterValue)
        {
            const string query = @"
                MERGE INTO Counters WITH (HOLDLOCK) AS Target
                USING (SELECT @Name AS Name, @Value AS Value) AS Source
                ON Target.Name = Source.Name
                WHEN MATCHED THEN UPDATE SET Target.Value = Source.Value
                WHEN NOT MATCHED THEN INSERT (Name, Value) VALUES (Source.Name, Source.Value);";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name", "CustomerCounter");
            cmd.Parameters.AddWithValue("@Value", counterValue);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}