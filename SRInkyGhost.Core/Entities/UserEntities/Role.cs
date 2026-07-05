using System.ComponentModel.DataAnnotations;

namespace SRInkyGhost.Core.Entities.UserEntities
{
	public class Role : BaseEntity
	{
		[MinLength(2)]
		public string Name { get; set; }

		public string? Description { get; set; }

		public List<User> Users { get; set; } = new List<User>();
	}
}
