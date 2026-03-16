using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Artem.TestP.Data.Repositories;

namespace Artem.TestP.Data.PostgreSql;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TestPDbContext>
{
    public TestPDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<TestPDbContext>();
        var connectionString = args.Length != 0 ? args[0] : "Server=localhost;Username=virto;Password=virto;Database=VirtoCommerce3;";

        builder.UseNpgsql(
            connectionString,
            options => options.MigrationsAssembly(typeof(PostgreSqlDataAssemblyMarker).Assembly.GetName().Name));

        return new TestPDbContext(builder.Options);
    }
}
