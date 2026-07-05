using SRInkyGhost.Core.Entities.Items;

namespace SRInkyGhost.Core.Entities.Containers
{
	public class Container : BaseEntity
	{
		public string Name { get; set; }
		public Guid? ParentId { get; set; }   // NULL = this is a ROOT (a "House")
		public Container? Parent { get; set; }
		public ICollection<Container> Children { get; set; } = new List<Container>();
		public Guid? TypeId { get; set; }     // optional: "House", "Floor", "Room", "Closet", "Shelf" — just a label
		public string? Metadata { get; set; }
		public ICollection<ContainerTags>? Tags { get; set; }
		public ICollection<Item> Items { get; set; } = new List<Item>();
		public ContainerType Type { get; set; }
	}
}
