namespace VideoGameLibrary.Data
{
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using VideoGameLibrary.Models;

    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Game> Games { get; set; }
        public DbSet<Friend> Friends { get; set; }
        public DbSet<Loan> Loans { get; set; }
    }