using System;
using System.Collections.Generic;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Data.Repositry;
using EchoLogyxErp.Accounting.Service.Security;

namespace EchoLogyxErp.Accounting.Service.Services
{
    public interface IUserService
    {
        IEnumerable<AppUser> GetUsers(bool includeInactive = false);

        AppUser GetUserById(long userId);

        long CreateUser(AppUser user, string plainPassword);

        bool UpdateUser(AppUser user, string plainPassword, bool changePassword);
    }

    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public IEnumerable<AppUser> GetUsers(bool includeInactive = false)
        {
            return _userRepository.GetUsers(includeInactive);
        }

        public AppUser GetUserById(long userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(userId));
            }

            return _userRepository.GetUserById(userId);
        }

        public long CreateUser(AppUser user, string plainPassword)
        {
            ValidateUserForSave(user, isUpdate: false);
            if (string.IsNullOrWhiteSpace(plainPassword))
            {
                throw new ArgumentException("Password is required for new users.", nameof(plainPassword));
            }

            user.PasswordHash = PasswordHasher.Hash(plainPassword);
            return _userRepository.CreateUser(user);
        }

        public bool UpdateUser(AppUser user, string plainPassword, bool changePassword)
        {
            ValidateUserForSave(user, isUpdate: true);
            if (changePassword)
            {
                if (string.IsNullOrWhiteSpace(plainPassword))
                {
                    throw new ArgumentException("Password is required when resetting password.", nameof(plainPassword));
                }

                user.PasswordHash = PasswordHasher.Hash(plainPassword);
            }

            return _userRepository.UpdateUser(user, changePassword);
        }

        private static void ValidateUserForSave(AppUser user, bool isUpdate)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            if (isUpdate && user.UserId <= 0)
            {
                throw new ArgumentException("UserId is required for update.", nameof(user));
            }

            if (string.IsNullOrWhiteSpace(user.UserName))
            {
                throw new ArgumentException("UserName is required.", nameof(user));
            }

            if (string.IsNullOrWhiteSpace(user.DisplayName))
            {
                throw new ArgumentException("DisplayName is required.", nameof(user));
            }

            if (user.RoleId <= 0)
            {
                throw new ArgumentException("RoleId is required.", nameof(user));
            }

            if (user.CompanyId <= 0)
            {
                throw new ArgumentException("CompanyId is required.", nameof(user));
            }

            if (isUpdate)
            {
                if (user.UpdatedBy <= 0)
                {
                    throw new ArgumentException("UpdatedBy is required for update.", nameof(user));
                }
            }
            else if (user.CreatedBy <= 0)
            {
                throw new ArgumentException("CreatedBy is required for create.", nameof(user));
            }
        }
    }
}