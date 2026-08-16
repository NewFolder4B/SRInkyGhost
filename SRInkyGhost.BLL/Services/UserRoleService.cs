using SRInkyGhost.Core.Common.Results;
using SRInkyGhost.Core.DTOs.UserDTOs;
using SRInkyGhost.Core.Entities.UserEntities;
using SRInkyGhost.Core.Interfaces.Services;
using SRInkyGhost.DAL.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRInkyGhost.BLL.Services
{
	public class UserRoleService : IUserRoleService
	{

		private readonly IUnitOfWork _unitOfWork;

		public UserRoleService(IUnitOfWork unitOfWork)
		{
			_unitOfWork = unitOfWork;
		}

		#region Show All The Roles


		public async Task<OperationResult<Role>> RoleFinder(string name, CancellationToken token)
		{
			OperationResult<Role> _catch = await _unitOfWork.genericRepository<Role>().SelectAll(false, r => r.Name.Equals(name), token);
			var role = _catch.DataList?.FirstOrDefault();
			if (role is not null)
				return new OperationResult<Role>()
				{
					Code = OperationCode.SelectSuccess,
					Data = role,
					Success = true,
					Message = "Role has found"
				};
			else
				return new OperationResult<Role>()
				{
					Code = OperationCode.SelectFailed,
					Success = false,
					Message = "Couldn't find the role"
				};
		}

		public async Task<OperationResult<Role>> RoleFinder(Guid id, CancellationToken token)
		{
			OperationResult<Role> _catch = await _unitOfWork.genericRepository<Role>().SelectAll(false, r => r.Id.Equals(id), token);
			var role = _catch.DataList?.FirstOrDefault();
			if (role is not null)
				return new OperationResult<Role>()
				{
					Code = OperationCode.SelectSuccess,
					Data = role,
					Success = true,
					Message = "Role has found"
				};
			else
				return new OperationResult<Role>()
				{
					Code = OperationCode.SelectFailed,
					Success = false,
					Message = "Couldn't find the role"
				};
		}


		public Task<OperationResult<Role>> ShowAllTheRoles(CancellationToken token)
		{
			throw new NotImplementedException();
		}

		#endregion

		#region Add Role

		public Task<OperationResult<Role>> AddRole(RoleDTO role, CancellationToken token)
		{
			throw new NotImplementedException();
		}

		#endregion

		#region Edit Role Information

		public Task<OperationResult<Role>> EditRoleInformation(RoleDTO role, CancellationToken token)
		{
			throw new NotImplementedException();
		}

		#endregion

		#region Remove Role

		public Task<OperationResult<Role>> RemoveRole(RoleDTO role, CancellationToken token)
		{
			throw new NotImplementedException();
		}

		public Task<OperationResult<Role>> RemoveRole(Guid id, CancellationToken token)
		{
			throw new NotImplementedException();
		}

		#endregion


		//------------------| User Role DataSheet |------------------\\

	}
}
