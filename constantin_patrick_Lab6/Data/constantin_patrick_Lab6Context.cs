using Microsoft.EntityFrameworkCore;
using constantin_patrick_Lab6.Models;

namespace constantin_patrick_Lab6.Data;

public class constantin_patrick_Lab6Context : DbContext
{
    public constantin_patrick_Lab6Context(DbContextOptions<constantin_patrick_Lab6Context> options) : base(options)
    {
    }

    public DbSet<Book> Book => Set<Book>();
    public DbSet<Publisher> Publisher => Set<Publisher>();
    public DbSet<Author> Author => Set<Author>();
        public DbSet<Category> Category => Set<Category>();
        public DbSet<BookCategory> BookCategory => Set<BookCategory>();
        public DbSet<Member> Member => Set<Member>();
        public DbSet<Borrowing> Borrowing => Set<Borrowing>();
}
