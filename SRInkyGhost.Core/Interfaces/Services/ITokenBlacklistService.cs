using SRInkyGhost.Core.DTOs.UserDTOs;
using SRInkyGhost.Core.Entities.UserEntities;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRInkyGhost.Core.Interfaces.Services
{
	public interface ITokenBlacklistService
	{
		public Task BlacklistTokenAsync(string jti, TimeSpan ttl);
		public Task<bool> IsBlacklistedAsync(string jti);
	}
}
