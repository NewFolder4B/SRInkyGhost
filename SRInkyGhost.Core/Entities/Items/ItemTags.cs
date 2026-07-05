using SRInkyGhost.Core.Entities.Items;

namespace SRInkyGhost.Core.Entities.Containers
{
	public class ItemTags : BaseEntity
	{
		public Guid TagId { get; set; }
		public Guid ItemId { get; set; }
		public Tag Tag { get; set; }
		public Item Item { get; set; }
	}
}
