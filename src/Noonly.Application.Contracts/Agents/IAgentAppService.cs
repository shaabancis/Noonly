using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Noonly.Agents;

public interface IAgentAppService : ICrudAppService<AgentDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateAgentDto>
{
}
