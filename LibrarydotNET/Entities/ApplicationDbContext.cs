using Microsoft.EntityFrameworkCore;

namespace LibrarydotNET.Entities;

public class ApplicationDbContext :DbContext
{
  public DbSet<LibraryEntity> Libraries { get; set; }
  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=Library;Trusted_Connection=true;");
    base.OnConfiguring(optionsBuilder);
  }
}