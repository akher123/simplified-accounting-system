using System;
using System.Data;

namespace EchoLogyxErp.Accounting.Data.Context
{
    /// <summary>
    /// Provides a scoped SQL connection for Dapper data access (not Entity Framework).
    /// Dispose at the end of the scope (e.g. per HTTP request) to release the connection.
    /// </summary>
    public interface IApplicationDbContext : IDisposable
    {
        /// <summary>
        /// Default Dapper command timeout in seconds for routine operations.
        /// </summary>
        int DefaultCommandTimeout { get; }

        /// <summary>
        /// Dapper command timeout in seconds for heavy report stored procedures.
        /// </summary>
        int ReportCommandTimeout { get; }

        /// <summary>
        /// Gets the underlying connection, opening it on first access if needed.
        /// </summary>
        IDbConnection DbConnection { get; }

        /// <summary>
        /// Starts a database transaction on the scoped connection.
        /// </summary>
        IDbTransaction BeginTransaction();
    }
}