using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Noonly.Collections;

public interface ICollectionAppService : ICrudAppService<CollectionDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateCollectionDto>
{
}
