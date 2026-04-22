using System;
using Noonly.Agents;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Noonly.Agents;

public class AgentAppService
    : CrudAppService<Agent, AgentDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateAgentDto>,
      IAgentAppService
{
    public AgentAppService(IRepository<Agent, Guid> repository)
        : base(repository)
    {
    }
}
