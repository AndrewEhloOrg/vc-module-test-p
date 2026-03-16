using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Artem.TestP.Data.Repositories;

namespace Artem.TestP.Data.SqlServer;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TestPDbContext>
{
    public TestPDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<TestPDbContext>();
        var connectionString = args.Length != 0 ? args[0] : "Server=(local);User=virto;Password=virto;Database=VirtoCommerce3;";

        builder.UseSqlServer(
            connectionString,
            options => options.MigrationsAssembly(typeof(SqlServerDataAssemblyMarker).Assembly.GetName().Name));

        return new TestPDbContext(builder.Options);
    }
}
