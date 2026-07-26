using SRInkyGhost.Core.Common.Results;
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
	public class UserRoleService : IUserService
	{

		private readonly IUnitOfWork _unitOfWork;

		UserRoleService(IUnitOfWork unitOfWork)
		{
		_unitOfWork = unitOfWork;
		}

		//------------------| User Role DataSheet |------------------\\

		// Never user this variable any where.

		private readonly List<Role> _DefaultRoles = new List<Role>
		{
			new Role { Name = "Admin", Description = "Administrator role with full access" },
			new Role { Name = "User", Description = "Regular user role with limited access" },
			new Role { Name = "Guest", Description = "Guest role with minimal access" }
		};

		//------------------| User Role DataSheet |------------------\\

		public Task<OperationResult<Role>> AddRole()
		{
			// find abo
		}

		public Task<OperationResult<Role>> ChangeRole()
		{
			throw new NotImplementedException();
		}

		public Task<OperationResult<Role>> EditRoleInformation()
		{
			throw new NotImplementedException();
		}

		public Task<OperationResult<Role>> RemoveRole()
		{
			throw new NotImplementedException();
		}
	}
}
