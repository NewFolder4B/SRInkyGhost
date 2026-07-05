namespace SRInkyGhost.Core.Entities.Containers
{
	public class ContainerType : BaseEntity
	{
		public string Name { get; set; }
		public string? desc { get; set; }
		public ICollection<Container>? Containers { get; set; }
	}
}
