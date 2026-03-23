using Abp.Domain.Uow;
using Abp.EntityFrameworkCore;
using Abp.MultiTenancy;
using Abp.Zero.EntityFrameworkCore;

namespace exam_webs.EntityFrameworkCore;

public class AbpZeroDbMigrator(
    IUnitOfWorkManager unitOfWorkManager,
    IDbPerTenantConnectionStringResolver connectionStringResolver,
    IDbContextResolver dbContextResolver) : AbpZeroDbMigrator<Exam_websDbContext>(
        unitOfWorkManager,
        connectionStringResolver,
        dbContextResolver)
{
}
