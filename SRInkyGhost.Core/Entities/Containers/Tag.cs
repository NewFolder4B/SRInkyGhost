namespace SRInkyGhost.Core.Entities.Containers
{
	public class Tag : BaseEntity
	{
		public string Name { get; set; }
		public ICollection<ContainerTags>? Containers { get; set; }
		public ICollection<ItemTags>? Items { get; set; }
	}
}
