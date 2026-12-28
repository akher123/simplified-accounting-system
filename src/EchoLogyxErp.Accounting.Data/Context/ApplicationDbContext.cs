using System;
using System.Data;
using System.Data.SqlClient;

namespace EchoLogyxErp.Accounting.Data.Context
{
    public class ApplicationDbContext : IApplicationDbContext
    {
        private readonly IDbConnection _dbConnection;
        private bool _disposed;

        public ApplicationDbContext(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("Connection string is required.", nameof(connectionString));
            }

            _dbConnection = new SqlConnection(connectionString);
        }

        public ApplicationDbContext(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection ?? throw new ArgumentNullException(nameof(dbConnection));
        }

        public IDbConnection DbConnection
        {
            get
            {
                ThrowIfDisposed();
                if (_dbConnection.State != ConnectionState.Open)
                {
                    _dbConnection.Open();
                }

                return _dbConnection;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            if (disposing)
            {
                _dbConnection?.Dispose();
            }

            _disposed = true;
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(ApplicationDbContext));
            }
        }
    }
}