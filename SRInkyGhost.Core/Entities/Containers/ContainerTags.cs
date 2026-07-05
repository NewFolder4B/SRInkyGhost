namespace SRInkyGhost.Core.Entities.Containers
{
	public class ContainerTags : BaseEntity
	{
		public Guid TagId { get; set; }
		public Guid ContainerId { get; set; }
		public Tag Tag { get; set; }
		public Container Container { get; set; }
	}
}
