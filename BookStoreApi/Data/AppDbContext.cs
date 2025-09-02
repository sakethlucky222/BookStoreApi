using Microsoft.EntityFrameworkCore;

namespace BookStoreApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // DbSet represents your SQL table
        public DbSet<Book> Books => Set<Book>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().HasData(
                new Book { BookId = 1, Title = "sag (2nd Edition)", Author = "Martin Fowler", Price = 48 },
                new Book { BookId = 2, Title = "C# in Depth", Author = "Jon Skeet", Price = 45 },
                new Book { BookId = 3, Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Price = 39.99m }
            );
        }
    }

    // Model class (mirrors your SQL Books table)
    public class Book
    {
        public int BookId { get; set; }   // matches primary key (int identity)
        public string? Title { get; set; }
        public string? Author { get; set; }
        public decimal Price { get; set; }
    }
}
