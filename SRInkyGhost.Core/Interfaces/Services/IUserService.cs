using SRInkyGhost.Core.Common.Results;
using SRInkyGhost.Core.Entities.UserEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRInkyGhost.Core.Interfaces.Services
{
	public interface IUserService
	{

		public Task<OperationResult<Role>> AddRole();

		public Task<OperationResult<Role>> ChangeRole();

		public Task<OperationResult<Role>> EditRoleInformation();

		public Task<OperationResult<Role>> RemoveRole();


	}
}
