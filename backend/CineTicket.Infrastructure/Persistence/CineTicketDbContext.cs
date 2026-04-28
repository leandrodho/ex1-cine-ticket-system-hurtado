using System;
using Microsoft.EntityFrameworkCore;
using CineTicket.Domain.Entities;

namespace CineTicket.Infrastructure.Persistence
{
    public class CineTicketDbContext : DbContext
    {
        public CineTicketDbContext(DbContextOptions<CineTicketDbContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; } = null!;
        public DbSet<Showtime> Showtimes { get; set; } = null!;
        public DbSet<Seat> Seats { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Ticket> Tickets { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Movie>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(250);
                entity.HasMany(e => e.Showtimes)
                      .WithOne(s => s.Movie)
                      .HasForeignKey(s => s.MovieId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Showtime>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.StartTime).IsRequired();
                entity.Property(e => e.EndTime).IsRequired();
                entity.HasMany(s => s.Seats)
                      .WithOne(seat => seat.Showtime)
                      .HasForeignKey(seat => seat.ShowtimeId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(s => s.Tickets)
                      .WithOne(t => t.Showtime)
                      .HasForeignKey(t => t.ShowtimeId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Seat>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Row).IsRequired().HasMaxLength(10);
                entity.Property(e => e.Number).IsRequired();
                entity.Property(e => e.IsAvailable).IsRequired();
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(320);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.HasMany(u => u.Tickets)
                      .WithOne(t => t.User)
                      .HasForeignKey(t => t.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Ticket>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(e => e.PurchasedAt).IsRequired();

                entity.HasOne(t => t.Showtime)
                      .WithMany(s => s.Tickets)
                      .HasForeignKey(t => t.ShowtimeId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.Seat)
                      .WithMany()
                      .HasForeignKey(t => t.SeatId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.User)
                      .WithMany(u => u.Tickets)
                      .HasForeignKey(t => t.UserId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
