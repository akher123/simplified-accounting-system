using System;
using System.Collections.Generic;
using EchoLogyxErp.Accounting.Data.Entities;
using EchoLogyxErp.Accounting.Data.Repositry;

namespace EchoLogyxErp.Accounting.Service.Services
{
    public interface IRoleService
    {
        IEnumerable<Role> GetRoles(bool includeInactive = false);

        Role GetRoleById(long roleId);
    }

    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;

        public RoleService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public IEnumerable<Role> GetRoles(bool includeInactive = false)
        {
            return _roleRepository.GetRoles(includeInactive);
        }

        public Role GetRoleById(long roleId)
        {
            if (roleId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(roleId));
            }

            return _roleRepository.GetRoleById(roleId);
        }
    }
}