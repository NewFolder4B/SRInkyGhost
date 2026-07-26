using SRInkyGhost.Core.Entities.Containers;
using SRInkyGhost.Core.Entities.Objects;

namespace SRInkyGhost.Core.Entities.Items
{
	public class Item : BaseEntity
	{
		public string Name { get; set; }
		public Guid ContainerId { get; set; }
		public Guid ItemTypeId { get; set; }
		public ICollection<ItemTags>? ItemTags { get; set; }
		public string? MetaData { get; set; }
		public string? ItemPic { get; set; }
		public Container Container { get; set; }
		public ItemType ItemType { get; set; }
	}
}
