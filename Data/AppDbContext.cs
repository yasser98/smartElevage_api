using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using smartElevage_api.Entities;

namespace smartElevage_api.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Animal> Animals { get; set; }

    public virtual DbSet<AnimalMedium> AnimalMedia { get; set; }

    public virtual DbSet<Conversation> Conversations { get; set; }

    public virtual DbSet<Delivery> Deliveries { get; set; }

    public virtual DbSet<HealthDocument> HealthDocuments { get; set; }

    public virtual DbSet<HealthRecord> HealthRecords { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<QrCode> QrCodes { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("pgcrypto");

        modelBuilder.Entity<Animal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("animals_pkey");

            entity.ToTable("animals");

            entity.HasIndex(e => e.City, "idx_animals_city");

            entity.HasIndex(e => e.FarmerId, "idx_animals_farmer");

            entity.HasIndex(e => e.Status, "idx_animals_status");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AgeMonths).HasColumnName("age_months");
            entity.Property(e => e.Breed).HasColumnName("breed");
            entity.Property(e => e.City).HasColumnName("city");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.FarmerId).HasColumnName("farmer_id");
            entity.Property(e => e.Gender).HasColumnName("gender");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");
            entity.Property(e => e.Species).HasColumnName("species");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'available'::text")
                .HasColumnName("status");
            entity.Property(e => e.WeightKg)
                .HasPrecision(6, 2)
                .HasColumnName("weight_kg");

            entity.HasOne(d => d.Farmer).WithMany(p => p.Animals)
                .HasForeignKey(d => d.FarmerId)
                .HasConstraintName("animals_farmer_id_fkey");
        });

        modelBuilder.Entity<AnimalMedium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("animal_media_pkey");

            entity.ToTable("animal_media");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AnimalId).HasColumnName("animal_id");
            entity.Property(e => e.DisplayOrder).HasColumnName("display_order");
            entity.Property(e => e.MediaType).HasColumnName("media_type");
            entity.Property(e => e.Url).HasColumnName("url");

            entity.HasOne(d => d.Animal).WithMany(p => p.AnimalMedia)
                .HasForeignKey(d => d.AnimalId)
                .HasConstraintName("animal_media_animal_id_fkey");
        });

        modelBuilder.Entity<Conversation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("conversations_pkey");

            entity.ToTable("conversations");

            entity.HasIndex(e => new { e.AnimalId, e.BuyerId }, "conversations_animal_id_buyer_id_key").IsUnique();

            entity.HasIndex(e => e.BuyerId, "idx_conv_buyer");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AnimalId).HasColumnName("animal_id");
            entity.Property(e => e.BuyerId).HasColumnName("buyer_id");
            entity.Property(e => e.FarmerId).HasColumnName("farmer_id");
            entity.Property(e => e.LastMessageAt).HasColumnName("last_message_at");

            entity.HasOne(d => d.Animal).WithMany(p => p.Conversations)
                .HasForeignKey(d => d.AnimalId)
                .HasConstraintName("conversations_animal_id_fkey");

            entity.HasOne(d => d.Buyer).WithMany(p => p.ConversationBuyers)
                .HasForeignKey(d => d.BuyerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("conversations_buyer_id_fkey");

            entity.HasOne(d => d.Farmer).WithMany(p => p.ConversationFarmers)
                .HasForeignKey(d => d.FarmerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("conversations_farmer_id_fkey");
        });

        modelBuilder.Entity<Delivery>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("deliveries_pkey");

            entity.ToTable("deliveries");

            entity.HasIndex(e => e.OrderId, "deliveries_order_id_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Address).HasColumnName("address");
            entity.Property(e => e.DeliveredAt).HasColumnName("delivered_at");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.ScheduledDate).HasColumnName("scheduled_date");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'scheduled'::text")
                .HasColumnName("status");
            entity.Property(e => e.TimeSlot).HasColumnName("time_slot");

            entity.HasOne(d => d.Order).WithOne(p => p.Delivery)
                .HasForeignKey<Delivery>(d => d.OrderId)
                .HasConstraintName("deliveries_order_id_fkey");
        });

        modelBuilder.Entity<HealthDocument>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("health_documents_pkey");

            entity.ToTable("health_documents");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.DocumentType).HasColumnName("document_type");
            entity.Property(e => e.DocumentUrl).HasColumnName("document_url");
            entity.Property(e => e.HealthRecordId).HasColumnName("health_record_id");

            entity.HasOne(d => d.HealthRecord).WithMany(p => p.HealthDocuments)
                .HasForeignKey(d => d.HealthRecordId)
                .HasConstraintName("health_documents_health_record_id_fkey");
        });

        modelBuilder.Entity<HealthRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("health_records_pkey");

            entity.ToTable("health_records");

            entity.HasIndex(e => e.AnimalId, "idx_health_animal");

            entity.HasIndex(e => e.NextDueDate, "idx_health_due").HasFilter("(next_due_date IS NOT NULL)");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AnimalId).HasColumnName("animal_id");
            entity.Property(e => e.NextDueDate).HasColumnName("next_due_date");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.RecordDate).HasColumnName("record_date");
            entity.Property(e => e.RecordType).HasColumnName("record_type");
            entity.Property(e => e.Title).HasColumnName("title");
            entity.Property(e => e.VetId).HasColumnName("vet_id");

            entity.HasOne(d => d.Animal).WithMany(p => p.HealthRecords)
                .HasForeignKey(d => d.AnimalId)
                .HasConstraintName("health_records_animal_id_fkey");

            entity.HasOne(d => d.Vet).WithMany(p => p.HealthRecords)
                .HasForeignKey(d => d.VetId)
                .HasConstraintName("health_records_vet_id_fkey");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("messages_pkey");

            entity.ToTable("messages");

            entity.HasIndex(e => new { e.ConversationId, e.SentAt }, "idx_messages_conv");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.ConversationId).HasColumnName("conversation_id");
            entity.Property(e => e.IsRead).HasColumnName("is_read");
            entity.Property(e => e.SenderId).HasColumnName("sender_id");
            entity.Property(e => e.SentAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("sent_at");

            entity.HasOne(d => d.Conversation).WithMany(p => p.Messages)
                .HasForeignKey(d => d.ConversationId)
                .HasConstraintName("messages_conversation_id_fkey");

            entity.HasOne(d => d.Sender).WithMany(p => p.Messages)
                .HasForeignKey(d => d.SenderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("messages_sender_id_fkey");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("orders_pkey");

            entity.ToTable("orders");

            entity.HasIndex(e => e.BuyerId, "idx_orders_buyer");

            entity.HasIndex(e => e.FarmerId, "idx_orders_farmer");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.AnimalId).HasColumnName("animal_id");
            entity.Property(e => e.BuyerId).HasColumnName("buyer_id");
            entity.Property(e => e.FarmerId).HasColumnName("farmer_id");
            entity.Property(e => e.OrderedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("ordered_at");
            entity.Property(e => e.PaymentMethod).HasColumnName("payment_method");
            entity.Property(e => e.PaymentStatus)
                .HasDefaultValueSql("'unpaid'::text")
                .HasColumnName("payment_status");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'pending'::text")
                .HasColumnName("status");

            entity.HasOne(d => d.Animal).WithMany(p => p.Orders)
                .HasForeignKey(d => d.AnimalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("orders_animal_id_fkey");

            entity.HasOne(d => d.Buyer).WithMany(p => p.OrderBuyers)
                .HasForeignKey(d => d.BuyerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("orders_buyer_id_fkey");

            entity.HasOne(d => d.Farmer).WithMany(p => p.OrderFarmers)
                .HasForeignKey(d => d.FarmerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("orders_farmer_id_fkey");
        });

        modelBuilder.Entity<QrCode>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("qr_codes_pkey");

            entity.ToTable("qr_codes");

            entity.HasIndex(e => e.AnimalId, "qr_codes_animal_id_key").IsUnique();

            entity.HasIndex(e => e.Code, "qr_codes_code_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.AnimalId).HasColumnName("animal_id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.GeneratedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("generated_at");
            entity.Property(e => e.PublicUrl).HasColumnName("public_url");

            entity.HasOne(d => d.Animal).WithOne(p => p.QrCode)
                .HasForeignKey<QrCode>(d => d.AnimalId)
                .HasConstraintName("qr_codes_animal_id_fkey");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("reviews_pkey");

            entity.ToTable("reviews");

            entity.HasIndex(e => new { e.OrderId, e.ReviewerId }, "reviews_order_id_reviewer_id_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Comment).HasColumnName("comment");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.Rating).HasColumnName("rating");
            entity.Property(e => e.RevieweeId).HasColumnName("reviewee_id");
            entity.Property(e => e.ReviewerId).HasColumnName("reviewer_id");

            entity.HasOne(d => d.Order).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("reviews_order_id_fkey");

            entity.HasOne(d => d.Reviewee).WithMany(p => p.ReviewReviewees)
                .HasForeignKey(d => d.RevieweeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("reviews_reviewee_id_fkey");

            entity.HasOne(d => d.Reviewer).WithMany(p => p.ReviewReviewers)
                .HasForeignKey(d => d.ReviewerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("reviews_reviewer_id_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.City).HasColumnName("city");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.FullName).HasColumnName("full_name");
            entity.Property(e => e.IsVerified).HasColumnName("is_verified");
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
            entity.Property(e => e.Phone).HasColumnName("phone");
            entity.Property(e => e.ProfilePhotoUrl).HasColumnName("profile_photo_url");
            entity.Property(e => e.Role).HasColumnName("role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
