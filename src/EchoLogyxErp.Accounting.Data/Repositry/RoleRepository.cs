using System.Collections.Generic;
using System.Data;
using Dapper;
using EchoLogyxErp.Accounting.Data.Context;
using EchoLogyxErp.Accounting.Data.Entities;

namespace EchoLogyxErp.Accounting.Data.Repositry
{
    public interface IRoleRepository
    {
        IEnumerable<Role> GetRoles(bool includeInactive = false);

        Role GetRoleById(long roleId);
    }

    public class RoleRepository : IRoleRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public RoleRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Role> GetRoles(bool includeInactive = false)
        {
            return _dbContext.DbConnection.Query<Role>(
                RoleStoredProcedures.GetRoles,
                new { IncludeInactive = includeInactive },
                commandType: CommandType.StoredProcedure);
        }

        public Role GetRoleById(long roleId)
        {
            return _dbContext.DbConnection.QueryFirstOrDefault<Role>(
                RoleStoredProcedures.GetRoleById,
                new { RoleId = roleId },
                commandType: CommandType.StoredProcedure);
        }
    }
}