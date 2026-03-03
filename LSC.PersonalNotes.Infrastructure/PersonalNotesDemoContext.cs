using System;
using System.Collections.Generic;
using LSC.PersonalNotes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LSC.PersonalNotes.Infrastructure;

public partial class PersonalNotesDemoContext : DbContext
{
    public PersonalNotesDemoContext()
    {
    }

    public PersonalNotesDemoContext(DbContextOptions<PersonalNotesDemoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Note> Notes { get; set; }

    public virtual DbSet<UserProfile> UserProfiles { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Categori__3214EC072B8F311F");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.User).WithMany(p => p.Categories).HasConstraintName("FK_Categories_UserProfile");
        });

        modelBuilder.Entity<Note>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Notes__3214EC07691121D1");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Category).WithMany(p => p.Notes).HasConstraintName("FK_Notes_Categories");

            entity.HasOne(d => d.User).WithMany(p => p.Notes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notes_UserProfile");
        });

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK_UserProfile_UserId");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())", "DF_UserProfile_CreatedOn");
            entity.Property(e => e.DisplayName).HasDefaultValue("Guest", "DF_UserProfile_DisplayName");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
