using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Noonly.Spaces;

public interface ISpaceAppService : ICrudAppService<SpaceDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateSpaceDto>
{
}
