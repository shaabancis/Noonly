using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Noonly.Pipelines;

public interface IPipelineAppService : ICrudAppService<PipelineDto, Guid, PagedAndSortedResultRequestDto, CreateUpdatePipelineDto>
{
}
