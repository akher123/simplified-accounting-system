using System.Collections.Generic;
using System.Data;
using Dapper;
using EchoLogyxErp.Accounting.Data.Context;
using EchoLogyxErp.Accounting.Data.Entities;

namespace EchoLogyxErp.Accounting.Data.Repositry
{
    public interface IUserRepository
    {
        IEnumerable<AppUser> GetUsers(bool includeInactive = false);

        AppUser GetUserById(long userId);

        AppUser GetUserByUserName(string userName);

        long CreateUser(AppUser user);

        bool UpdateUser(AppUser user, bool updatePassword);

        void UpdateLastLogin(long userId);
    }

    public class UserRepository : IUserRepository
    {
        private readonly IApplicationDbContext _dbContext;

        public UserRepository(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<AppUser> GetUsers(bool includeInactive = false)
        {
            return _dbContext.DbConnection.Query<AppUser>(
                UserStoredProcedures.GetUsers,
                new { IncludeInactive = includeInactive },
                commandType: CommandType.StoredProcedure);
        }

        public AppUser GetUserById(long userId)
        {
            return _dbContext.DbConnection.QueryFirstOrDefault<AppUser>(
                UserStoredProcedures.GetUserById,
                new { UserId = userId },
                commandType: CommandType.StoredProcedure);
        }

        public AppUser GetUserByUserName(string userName)
        {
            return _dbContext.DbConnection.QueryFirstOrDefault<AppUser>(
                UserStoredProcedures.GetUserByUserName,
                new { UserName = userName },
                commandType: CommandType.StoredProcedure);
        }

        public long CreateUser(AppUser user)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@UserName", user.UserName);
            parameters.Add("@DisplayName", user.DisplayName);
            parameters.Add("@Email", user.Email);
            parameters.Add("@PasswordHash", user.PasswordHash);
            parameters.Add("@RoleId", user.RoleId);
            parameters.Add("@CompanyId", user.CompanyId);
            parameters.Add("@IsActive", user.IsActive);
            parameters.Add("@CreatedBy", user.CreatedBy);
            parameters.Add("@UserId", dbType: DbType.Int64, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                UserStoredProcedures.CreateUser,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<long>("@UserId");
        }

        public bool UpdateUser(AppUser user, bool updatePassword)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", user.UserId);
            parameters.Add("@UserName", user.UserName);
            parameters.Add("@DisplayName", user.DisplayName);
            parameters.Add("@Email", user.Email);
            parameters.Add("@PasswordHash", user.PasswordHash);
            parameters.Add("@UpdatePassword", updatePassword);
            parameters.Add("@RoleId", user.RoleId);
            parameters.Add("@CompanyId", user.CompanyId);
            parameters.Add("@IsActive", user.IsActive);
            parameters.Add("@UpdatedBy", user.UpdatedBy);
            parameters.Add("@Success", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            _dbContext.DbConnection.Execute(
                UserStoredProcedures.UpdateUser,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<bool>("@Success");
        }

        public void UpdateLastLogin(long userId)
        {
            _dbContext.DbConnection.Execute(
                UserStoredProcedures.UpdateUserLastLogin,
                new { UserId = userId },
                commandType: CommandType.StoredProcedure);
        }
    }
}