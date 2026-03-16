using Abp.Application.Services;
using exam_webs.MultiTenancy.Dto;

namespace exam_webs.MultiTenancy;

public interface ITenantAppService : IAsyncCrudAppService<TenantDto, int, PagedTenantResultRequestDto, CreateTenantDto, TenantDto>
{
}

