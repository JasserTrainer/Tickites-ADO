using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MarketStore.Models
{
    public partial class StoresContext : DbContext
    {
        public StoresContext()
        {
        }

        public StoresContext(DbContextOptions<StoresContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Cart> Cart { get; set; }
        public virtual DbSet<CartItem> CartItem { get; set; }
        public virtual DbSet<Category> Category { get; set; }
        public virtual DbSet<Login> Login { get; set; }
        public virtual DbSet<PaymentMethod> PaymentMethod { get; set; }
        public virtual DbSet<Products> Products { get; set; }
        public virtual DbSet<Role> Role { get; set; }
        public virtual DbSet<Sailing> Sailing { get; set; }
        public virtual DbSet<Store> Store { get; set; }
        public virtual DbSet<Testimonials> Testimonials { get; set; }
        public virtual DbSet<User> User { get; set; }
        public virtual DbSet<User2> User2 { get; set; }
        public virtual DbSet<Verification> Verification { get; set; }
        public virtual DbSet<WishList> WishList { get; set; }
        public virtual DbSet<WishListItem> WishListItem { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
                optionsBuilder.UseSqlServer("Server=JASSER\\SQLEXPRESS;Database=Stores;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.Property(e => e.IsActive).HasColumnName("isActive");

                entity.Property(e => e.OwnerId).HasColumnName("ownerId");

                entity.HasOne(d => d.Owner)
                    .WithMany(p => p.Cart)
                    .HasForeignKey(d => d.OwnerId)
                    .HasConstraintName("FK_Cart_User");
            });

            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.Property(e => e.Quantity).HasColumnName("quantity");

                entity.Property(e => e.TickietiesId).HasColumnName("tickietiesId");

                entity.HasOne(d => d.Cart)
                    .WithMany(p => p.CartItem)
                    .HasForeignKey(d => d.CartId)
                    .HasConstraintName("FK_CartItem_Cart");

                entity.HasOne(d => d.Tickieties)
                    .WithMany(p => p.CartItem)
                    .HasForeignKey(d => d.TickietiesId)
                    .HasConstraintName("FK_CartItem_Tickietes");
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(e => e.Name)
                    .HasMaxLength(150)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Login>(entity =>
            {
                entity.Property(e => e.Email)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Password)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.Login)
                    .HasForeignKey(d => d.RoleId)
                    .HasConstraintName("FK_Login_Role");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Login)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_Login_User");
            });

            modelBuilder.Entity<PaymentMethod>(entity =>
            {
                entity.Property(e => e.Balance).HasColumnName("balance");

                entity.Property(e => e.Code).HasColumnName("code");

                entity.Property(e => e.Email)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Expire)
                    .HasColumnName("expire")
                    .HasColumnType("date");

                entity.Property(e => e.Password)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.UserId).HasColumnName("userId");

                entity.Property(e => e.Visanumber)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.PaymentMethod)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_PaymentMethod_User");
            });

            modelBuilder.Entity<Products>(entity =>
            {
                entity.Property(e => e.AddingDate).HasColumnType("date");

                entity.Property(e => e.Description)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.ExpireDate).HasColumnType("date");

                entity.Property(e => e.Image)
                    .HasMaxLength(1050)
                    .IsUnicode(false);

                entity.Property(e => e.MaxCount).HasColumnName("maxCount");

                entity.Property(e => e.Number)
                    .HasColumnName("number")
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.OwnerId).HasColumnName("ownerId");

                entity.Property(e => e.ProvidedCompany)
                    .HasColumnName("providedCompany")
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Quantity).HasColumnName("quantity");

                entity.Property(e => e.Title)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.HasOne(d => d.Category)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.CategoryId)
                    .HasConstraintName("FK_Tickietes_Category");

                entity.HasOne(d => d.Owner)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.OwnerId)
                    .HasConstraintName("FK_Tickietes_User");

                entity.HasOne(d => d.Store)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.StoreId)
                    .HasConstraintName("FK_Products_Store");
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.Property(e => e.RoleName)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Sailing>(entity =>
            {
                entity.Property(e => e.OrderCode)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PaymentId).HasColumnName("PaymentID");

                entity.Property(e => e.SaleDate).HasColumnType("date");

                entity.Property(e => e.TotalPrice).HasColumnName("totalPrice");

                entity.HasOne(d => d.Cart)
                    .WithMany(p => p.Sailing)
                    .HasForeignKey(d => d.CartId)
                    .HasConstraintName("FK_Sailing_Cart");

                entity.HasOne(d => d.Payment)
                    .WithMany(p => p.Sailing)
                    .HasForeignKey(d => d.PaymentId)
                    .HasConstraintName("FK_Sailing_PaymentMethod");
            });

            modelBuilder.Entity<Store>(entity =>
            {
                entity.Property(e => e.Image)
                    .HasMaxLength(1050)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .HasMaxLength(1050)
                    .IsUnicode(false);

                entity.HasOne(d => d.Category)
                    .WithMany(p => p.Store)
                    .HasForeignKey(d => d.CategoryId)
                    .HasConstraintName("FK_Store_Category");
            });

            modelBuilder.Entity<Testimonials>(entity =>
            {
                entity.Property(e => e.Comment)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Testimonials)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_Testimonials_User");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.Image)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Phone)
                    .HasMaxLength(150)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<User2>(entity =>
            {
                entity.HasKey(e => e.UserId);

                entity.Property(e => e.Email)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Image)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Password)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Phone)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.User2)
                    .HasForeignKey(d => d.RoleId)
                    .HasConstraintName("FK_User2_Role");
            });

            modelBuilder.Entity<Verification>(entity =>
            {
                entity.Property(e => e.Code)
                    .HasMaxLength(6)
                    .IsUnicode(false);

                entity.Property(e => e.Email)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ExpireDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<WishList>(entity =>
            {
                entity.HasOne(d => d.Owner)
                    .WithMany(p => p.WishList)
                    .HasForeignKey(d => d.OwnerId)
                    .HasConstraintName("FK_WishList_User");
            });

            modelBuilder.Entity<WishListItem>(entity =>
            {
                entity.Property(e => e.WishListItemId).HasColumnName("WishListItemID");

                entity.HasOne(d => d.Tickites)
                    .WithMany(p => p.WishListItem)
                    .HasForeignKey(d => d.TickitesId)
                    .HasConstraintName("FK_Table_1_Tickietes");

                entity.HasOne(d => d.WishList)
                    .WithMany(p => p.WishListItem)
                    .HasForeignKey(d => d.WishListId)
                    .HasConstraintName("FK_Table_1_WishList");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
