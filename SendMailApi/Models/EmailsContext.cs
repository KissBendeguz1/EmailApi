using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SendMailApi.Models;

public partial class EmailsContext : DbContext
{
    public EmailsContext()
    {
    }

    public EmailsContext(DbContextOptions<EmailsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<User> Users { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Users", "Emails");

            entity.Property(e => e.Body).HasColumnType("text");
            entity.Property(e => e.RegTime).HasColumnType("timestamp");
            entity.Property(e => e.Subject).HasMaxLength(50);
            entity.Property(e => e.To).HasMaxLength(40);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
