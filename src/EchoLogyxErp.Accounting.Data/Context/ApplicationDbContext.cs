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

        public int DefaultCommandTimeout => 30;

        public int ReportCommandTimeout => 120;

        public IDbConnection DbConnection
        {
            get
            {
                ThrowIfDisposed();
                EnsureConnectionOpen();
                return _dbConnection;
            }
        }

        public IDbTransaction BeginTransaction()
        {
            ThrowIfDisposed();
            EnsureConnectionOpen();
            return _dbConnection.BeginTransaction();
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

            if (disposing && _dbConnection != null)
            {
                if (_dbConnection.State != ConnectionState.Closed)
                {
                    _dbConnection.Close();
                }

                _dbConnection.Dispose();
            }

            _disposed = true;
        }

        private void EnsureConnectionOpen()
        {
            if (_dbConnection.State == ConnectionState.Broken)
            {
                _dbConnection.Close();
            }

            if (_dbConnection.State != ConnectionState.Open)
            {
                _dbConnection.Open();
            }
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