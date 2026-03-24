using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using LLoSystem.Models;

namespace LLoSystem.Data;

public class LLOActivityDbContextFactory : IDesignTimeDbContextFactory<LLOActivityDbContext>
{
    public LLOActivityDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<LLOActivityDbContext>();
        optionsBuilder.UseSqlite("Data Source=LLOActivity.db");
        return new LLOActivityDbContext(optionsBuilder.Options);
    }
}
