using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Noonly.Skills;

public interface ISkillAppService : ICrudAppService<SkillDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateSkillDto>
{
}
