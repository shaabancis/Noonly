using System;
using Noonly.Pipelines;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Noonly.Pipelines;

public class PipelineAppService
    : CrudAppService<Pipeline, PipelineDto, Guid, PagedAndSortedResultRequestDto, CreateUpdatePipelineDto>,
      IPipelineAppService
{
    public PipelineAppService(IRepository<Pipeline, Guid> repository)
        : base(repository)
    {
    }
}
