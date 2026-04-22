using System;
using Noonly.Spaces;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Noonly.Spaces;

public class SpaceAppService
    : CrudAppService<Space, SpaceDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateSpaceDto>,
      ISpaceAppService
{
    public SpaceAppService(IRepository<Space, Guid> repository)
        : base(repository)
    {
    }
}
