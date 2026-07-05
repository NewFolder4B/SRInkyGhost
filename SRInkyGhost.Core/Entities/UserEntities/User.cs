namespace SRInkyGhost.Core.Entities.UserEntities
{
	public class User : BaseEntity
	{
		public Guid RoleID { get; set; }

		public string Username { get; set; }
		public DateTime? LastLogin { get; set; }
		public string Password { get; set; }

		public Role Role { get; set; }

	}
}
