using Noonly.Agents;
using Noonly.Collections;
using Noonly.Documents;
using Noonly.Pipelines;
using Noonly.Skills;
using Noonly.Spaces;
using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace Noonly;

[Mapper]
public partial class NoonlyApplicationMappers
{
    // Spaces
    public partial SpaceDto SpaceToSpaceDto(Space source);
    public partial void CreateUpdateSpaceDtoToSpace(CreateUpdateSpaceDto source, Space target);

    // Documents
    public partial DocumentDto DocumentToDocumentDto(Document source);
    public partial void CreateUpdateDocumentDtoToDocument(CreateUpdateDocumentDto source, Document target);

    // Collections
    public partial CollectionDto CollectionToCollectionDto(Collection source);
    public partial void CreateUpdateCollectionDtoToCollection(CreateUpdateCollectionDto source, Collection target);

    // Pipelines
    public partial PipelineDto PipelineToPipelineDto(Pipeline source);
    public partial void CreateUpdatePipelineDtoToPipeline(CreateUpdatePipelineDto source, Pipeline target);

    // Skills
    public partial SkillDto SkillToSkillDto(Skill source);
    public partial void CreateUpdateSkillDtoToSkill(CreateUpdateSkillDto source, Skill target);

    // Agents
    public partial AgentDto AgentToAgentDto(Agent source);
    public partial void CreateUpdateAgentDtoToAgent(CreateUpdateAgentDto source, Agent target);
}
