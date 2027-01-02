using AvestanCorpus.Models;
using Microsoft.EntityFrameworkCore;

namespace AvestanCorpus.Data;

public class AvestanDbContext : DbContext
{
    public AvestanDbContext(DbContextOptions<AvestanDbContext> options) : base(options) { }

    public DbSet<Alphabet> Alphabets => Set<Alphabet>();
    public DbSet<Vocabulary> Vocabularies => Set<Vocabulary>();
    public DbSet<AvestanText> AvestanTexts => Set<AvestanText>();
}
