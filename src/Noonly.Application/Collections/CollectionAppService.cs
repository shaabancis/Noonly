using System;
using Noonly.Collections;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Noonly.Collections;

public class CollectionAppService
    : CrudAppService<Collection, CollectionDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateCollectionDto>,
      ICollectionAppService
{
    public CollectionAppService(IRepository<Collection, Guid> repository)
        : base(repository)
    {
    }
}
