using LibraryManagementSystem.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace LibraryManagementSystem.API.Data
{
  public class LibraryContext : DbContext
  {
    public LibraryContext(DbContextOptions<LibraryContext> options) : base(options)
    {
    }

    public DbSet<Book> Books { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      modelBuilder.Entity<Book>().HasData(
          new Book { Id = 1, Title = "The Hitchhiker's Guide to the Galaxy", Author = "Douglas Adams", PublicationYear = 1979 },
          new Book { Id = 2, Title = "Pride and Prejudice", Author = "Jane Austen", PublicationYear = 1813 },
          new Book { Id = 3, Title = "1984", Author = "George Orwell", PublicationYear = 1949 }
      );
    }
  }
}