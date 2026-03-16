using Abp.Zero.EntityFrameworkCore;
using exam_webs.Authorization.Roles;
using exam_webs.Authorization.Users;
using exam_webs.MultiTenancy;
using Microsoft.EntityFrameworkCore;

namespace exam_webs.EntityFrameworkCore;

public class exam_websDbContext : AbpZeroDbContext<Tenant, Role, User, exam_websDbContext>
{
    /* Define a DbSet for each entity of the application */

    public exam_websDbContext(DbContextOptions<exam_websDbContext> options)
        : base(options)
    {
    }
}
