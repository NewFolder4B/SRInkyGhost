using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using SRInkyGhost.Core.Entities;
using SRInkyGhost.Core.Entities.Containers;
using SRInkyGhost.Core.Entities.Items;
using SRInkyGhost.Core.Entities.Objects;
using SRInkyGhost.Core.Entities.UserEntities;

namespace SRInkyGhost.DAL.DbContexts
{
	public class SRInkyGhostDbContext : DbContext
	{
		public SRInkyGhostDbContext(DbContextOptions<SRInkyGhostDbContext> options) : base(options)
		{
		}
		#region GenericDbSet
		public DbSet<T> Set<T>() where T : BaseEntity => base.Set<T>();

		#endregion
		protected override void OnModelCreating(ModelBuilder builder)
		{
			//------------------| UserEntites |------------------\\
			#region User

			builder.Entity<User>(
				user =>
				{
					user.HasKey(u => u.Id);
					user.Property(x => x.DateCreate).HasColumnType("timestamptz");
					user.Property(x => x.DateUpdate).HasColumnType("timestamptz");
					user.Property(x => x.DeletedAt).HasColumnType("timestamptz");
					user.HasIndex(u => u.Username).IsUnique();
					user.Property(u => u.Username).IsRequired().HasMaxLength(25);
					user.Property(u => u.Password).IsRequired().HasMaxLength(256);
					user.HasOne(u => u.Role).WithMany(r => r.Users).HasForeignKey(user => user.RoleID).OnDelete(DeleteBehavior.Restrict);
				});

			#endregion

			#region Role
			builder.Entity<Role>(
				role =>
				{
					role.HasKey(r => r.Id);
					role.Property(x => x.DateCreate).HasColumnType("timestamptz");
					role.Property(x => x.DateUpdate).HasColumnType("timestamptz");
					role.Property(x => x.DeletedAt).HasColumnType("timestamptz");
					role.Property(r => r.Name).IsRequired().HasMaxLength(50);
					role.Property(r => r.Description).HasMaxLength(255);
				}
				);
			#endregion
			//------------------| UserEntites |------------------\\

			//------------------| Containers |------------------\\
			#region Container
			builder.Entity<Core.Entities.Containers.Container>(container =>
			{
				container.HasKey(c => c.Id);
				container.Property(x => x.DateCreate).HasColumnType("timestamptz");
				container.Property(x => x.DateUpdate).HasColumnType("timestamptz");
				container.Property(x => x.DeletedAt).HasColumnType("timestamptz");
				container.Property(c => c.Name).IsRequired().HasMaxLength(50);
				container.Property(c => c.Metadata).HasColumnType("jsonb");
				container.HasMany(c => c.Items).WithOne(item => item.Container).HasForeignKey(item => item.ContainerId).OnDelete(DeleteBehavior.Restrict);
				container.HasMany(c => c.Children).WithOne(c => c.Parent).HasForeignKey(c => c.ParentId).OnDelete(DeleteBehavior.Restrict);
				container.HasMany(c => c.Tags).WithOne(ct => ct.Container).HasForeignKey(ct => ct.ContainerId).OnDelete(DeleteBehavior.Cascade);
				container.HasOne(c => c.Type).WithMany(ct => ct.Containers).HasForeignKey(c => c.TypeId).OnDelete(DeleteBehavior.Restrict);

			});
			#endregion

			#region ContainerTages
			builder.Entity<ContainerTags>(containerTags =>
			{
				containerTags.HasKey(ct => ct.Id);
				containerTags.Property(x => x.DateCreate).HasColumnType("timestamptz");
				containerTags.Property(x => x.DateUpdate).HasColumnType("timestamptz");
				containerTags.Property(x => x.DeletedAt).HasColumnType("timestamptz");
				containerTags.HasIndex(ct => new { ct.ContainerId, ct.TagId }).IsUnique();
				containerTags.HasOne(ct => ct.Tag).WithMany(tag => tag.Containers).HasForeignKey(ct => ct.TagId).OnDelete(DeleteBehavior.Cascade);
				//containerTags.HasOne(ct => ct.Container).WithMany(c => c.Tags).HasForeignKey(ct => ct.ContainerId);
			});
			#endregion

			#region ContainerType
			builder.Entity<ContainerType>(containerType =>
			{
				containerType.HasKey(ct => ct.Id);
				containerType.Property(x => x.DateCreate).HasColumnType("timestamptz");
				containerType.Property(x => x.DateUpdate).HasColumnType("timestamptz");
				containerType.Property(x => x.DeletedAt).HasColumnType("timestamptz");
				containerType.Property(ct => ct.desc).HasMaxLength(256);
				containerType.Property(ct => ct.Name).IsRequired().HasMaxLength(50);
			});
			#endregion
			//------------------| Containers |------------------\\

			//------------------| Item |------------------\\
			#region Item
			builder.Entity<Item>(item =>
			{
				item.HasKey(i => i.Id);
				item.Property(x => x.DateCreate).HasColumnType("timestamptz");
				item.Property(x => x.DateUpdate).HasColumnType("timestamptz");
				item.Property(x => x.DeletedAt).HasColumnType("timestamptz");
				item.Property(i => i.MetaData).HasColumnType("jsonb");
				item.Property(i => i.ItemPic).HasMaxLength(256);
				item.HasOne(i => i.ItemType).WithMany(it => it.Items).HasForeignKey(i => i.ItemTypeId).OnDelete(DeleteBehavior.Restrict);
			});
			#endregion

			#region ItemTags
			builder.Entity<ItemTags>(itemTags =>
			{
				itemTags.HasKey(it => it.Id);
				itemTags.Property(x => x.DateCreate).HasColumnType("timestamptz");
				itemTags.Property(x => x.DateUpdate).HasColumnType("timestamptz");
				itemTags.Property(x => x.DeletedAt).HasColumnType("timestamptz");
				itemTags.HasIndex(it => new { it.ItemId, it.TagId }).IsUnique();
				itemTags.HasOne(it => it.Item).WithMany(i => i.ItemTags).HasForeignKey(it => it.ItemId).OnDelete(DeleteBehavior.Cascade);
			});
			#endregion

			#region ItemType
			builder.Entity<ItemType>(itemType =>
			{
				itemType.HasKey(it => it.Id);
				itemType.Property(x => x.DateCreate).HasColumnType("timestamptz");
				itemType.Property(x => x.DateUpdate).HasColumnType("timestamptz");
				itemType.Property(x => x.DeletedAt).HasColumnType("timestamptz");
				itemType.Property(it => it.Name).IsRequired().HasMaxLength(50);
				itemType.Property(it => it.Description).HasMaxLength(256);

			});
			#endregion
			//------------------| Item |------------------\\

			//------------------| Tag |------------------\\
			#region Tag
			builder.Entity<Tag>(tag =>
			{
				tag.HasKey(t => t.Id);
				tag.HasIndex(t => t.Name).IsUnique();
				tag.Property(t => t.Name).HasMaxLength(50);
				tag.Property(x => x.DateCreate).HasColumnType("timestamptz");
				tag.Property(x => x.DateUpdate).HasColumnType("timestamptz");
				tag.Property(x => x.DeletedAt).HasColumnType("timestamptz");

				tag.HasMany(t => t.Items).WithOne(it => it.Tag).HasForeignKey(t => t.TagId).OnDelete(DeleteBehavior.Cascade);
			});
			#endregion
			//------------------| Tag |------------------\\

			builder.Entity<Role>().HasData(
			new Role
			{
				Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
				Name = "Admin",
				Description = "Administrator role with full access",
				DateCreate = new DateTime(2026, 7, 28, 0, 0, 0, DateTimeKind.Utc)

			},
			new Role
			{
				Id = Guid.Parse("99999999-9999-9999-9999-999999999999"),
				Name = "Root",
				Description = "Root role with system access",
				DateCreate = new DateTime(2026, 7, 28, 0, 0, 0, DateTimeKind.Utc)

			},
			new Role
			{
				Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
				Name = "Standard User",
				Description = "Regular user role with limited access",
				DateCreate = new DateTime(2026, 7, 28, 0, 0, 0, DateTimeKind.Utc)
			},
			new Role
			{
				Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
				Name = "Guest",
				Description = "Guest role with minimal access",
				DateCreate = new DateTime(2026, 7, 28, 0, 0, 0, DateTimeKind.Utc)
			});

			builder.Entity<User>().HasData(
			new User
			{
				Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
				Username = "Administrator",
				Password = "$2a$12$fVzhaUOGH1OISVr4E15LyeXEW5qd/Mnt8FIBLls7eFaXbLiwP.GIe",
				RoleID = Guid.Parse("22222222-2222-2222-2222-222222222222"),
				DateCreate = new DateTime(2026, 7, 28, 0, 0, 0, DateTimeKind.Utc)
			});
		}
	}
}
