using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace exam_webs.EntityFrameworkCore;

public static class exam_websDbContextConfigurer
{
    public static void Configure(DbContextOptionsBuilder<exam_websDbContext> builder, string connectionString)
    {
        builder.UseSqlServer(connectionString);
    }

    public static void Configure(DbContextOptionsBuilder<exam_websDbContext> builder, DbConnection connection)
    {
        builder.UseSqlServer(connection);
    }
}
