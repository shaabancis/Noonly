namespace Noonly.Pipelines;

public enum PipelineStepType
{
    VirusScan = 0,
    FormatNormalization = 1,
    Ocr = 2,
    Classification = 3,
    Extraction = 4,
    Embedding = 5,
    Indexing = 6,
    Custom = 99
}
