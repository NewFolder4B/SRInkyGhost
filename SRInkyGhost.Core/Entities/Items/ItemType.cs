using SRInkyGhost.Core.Entities.Items;

namespace SRInkyGhost.Core.Entities.Objects
{
	public class ItemType : BaseEntity
	{
		public string Name { get; set; }
		public string? Description { get; set; }
		public ICollection<Item>? Items { get; set; }
	}
}
