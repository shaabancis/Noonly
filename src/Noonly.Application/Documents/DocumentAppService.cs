using System;
using Noonly.Documents;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Noonly.Documents;

public class DocumentAppService
    : CrudAppService<Document, DocumentDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateDocumentDto>,
      IDocumentAppService
{
    public DocumentAppService(IRepository<Document, Guid> repository)
        : base(repository)
    {
    }
}
