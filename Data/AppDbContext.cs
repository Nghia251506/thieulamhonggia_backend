using System.ComponentModel;
using System.Net.Http.Headers;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore;
using ThieuLamHongGiaApi.Models;

namespace ThieuLamHongGiaApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Show> Shows { get; set; }
        public DbSet<ShowType> ShowTypes { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Setting> Settings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<User>(e =>
            {
                e.ToTable("users");
                e.HasKey("id");
                e.Property(x => x.FullName).HasColumnName("full_name");
                e.Property(x => x.Email).HasColumnName("email");
                e.Property(x => x.Phone).HasColumnName("phone");
                e.Property(x => x.PasswordHash).HasColumnName("password_hash");
                e.Property(x => x.PasswordAlgo).HasColumnName("password_algo");
                e.Property(x => x.Role).HasColumnName("role");
                e.Property(x => x.Status).HasColumnName("status");
                e.Property(x => x.LastLoginAt).HasColumnName("last_login_at");
                e.Property(x => x.CreatedAt).HasColumnName("created_at");
                e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            });

            modelBuilder.Entity<ShowType>(e =>
            {
                e.ToTable("show_types");
                e.HasKey("id");
                e.Property(x => x.Name).HasColumnName("name");
                e.Property(x => x.Slug).HasColumnName("slug");
                e.Property(x => x.Description).HasColumnName("description");
                e.Property(x => x.IsActive).HasColumnName("is_active");
                e.Property(x => x.CreatedAt).HasColumnName("created_at");
                e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            });
            modelBuilder.Entity<ProductType>(e =>
            {
                e.ToTable("product_types");
                e.HasKey("id");
                e.Property(x => x.Name).HasColumnName("name");
                e.Property(x => x.Slug).HasColumnName("slug");
                e.Property(x => x.Description).HasColumnName("description");
                e.Property(x => x.IsActive).HasColumnName("is_active");
                e.Property(x => x.CreatedAt).HasColumnName("created_at");
                e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            });
            modelBuilder.Entity<Category>(e =>
            {
                e.ToTable("categories");
                e.HasKey("id");
                e.Property(x => x.Name).HasColumnName("name");
                e.Property(x => x.Slug).HasColumnName("slug");
                e.Property(x => x.Description).HasColumnName("description");
                e.Property(x => x.ParentId).HasColumnName("parent_id");
                e.Property(x => x.Scope).HasColumnName("scope");
                e.Property(x => x.IsActive).HasColumnName("is_active");
                e.Property(x => x.CreatedAt).HasColumnName("created_at");
                e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
                e.HasOne(x => x.Parent)
                .WithMany()
                .HasForeignKey(x => x.ParentId)
                .OnDelete(DeleteBehavior.Retrict)
                .HasContrainName("fk_categories_parent");
            });
            modelBuilder.Entity<Show>(e =>
            {
                e.ToTable("shows");
                e.HasKey(x => x.Id);
                e.Property(x => x.Title).HasColumnName("title");
                e.Property(x => x.Slug).HasColumnName("slug");
                e.Property(x => x.ShowTypeId).HasColumnName("show_type_id");
                e.Property(x => x.CategoryId).HasColumnName("category_id");
                e.Property(x => x.Description).HasColumnName("description");
                e.Property(x => x.CoverImageUrl).HasColumnName("cover_image_url");
                e.Property(x => x.VenueName).HasColumnName("venue_name");
                e.Property(x => x.AddressLine).HasColumnName("address_line");
                e.Property(x => x.City).HasColumnName("city");
                e.Property(x => x.Capacity).HasColumnName("capacity");
                e.Property(x => x.StartTime).HasColumnName("start_time");
                e.Property(x => x.EndTime).HasColumnName("end_time");
                e.Property(x => x.BasePrice).HasColumnName("base_price");
                e.Property(x => x.Currency).HasColumnName("currency");
                e.Property(x => x.Status).HasColumnName("status");
                e.Property(x => x.CreatedBy).HasColumnName("created_by");
                e.Property(x => x.CreatedAt).HasColumnName("created_at");
                e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
                e.HasOne(x => x.ShowType)
                 .WithMany()
                 .HasForeignKey(x => x.ShowTypeId)
                 .OnDelete(DeleteBehavior.Retrict)
                 .HasContrainName("fk_shows_category");
                e.HasOne(x => x.Category)
                .WithMany()
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Retrict)
                .HasContrainName("fk_shows_created_by");
                e.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedBy)
                .OnDelete(DeleteBehavior.Retrict)
                .HasContrainName("fk_shows_created_by");
            });

            


        }
    }
}