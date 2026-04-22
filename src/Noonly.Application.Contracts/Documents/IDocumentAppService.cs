using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Noonly.Documents;

public interface IDocumentAppService : ICrudAppService<DocumentDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateDocumentDto>
{
}
