using System;
using Noonly.Skills;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Noonly.Skills;

public class SkillAppService
    : CrudAppService<Skill, SkillDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateSkillDto>,
      ISkillAppService
{
    public SkillAppService(IRepository<Skill, Guid> repository)
        : base(repository)
    {
    }
}
