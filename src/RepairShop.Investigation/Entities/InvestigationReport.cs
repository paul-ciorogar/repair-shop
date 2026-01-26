namespace RepairShop.Investigation.Entities;

public class InvestigationReport
{
    public Guid Id { get; private set; }
    public Guid RequestId { get; private set; }
    public DateTime InvestigatedAt { get; private set; }
    public string DiagnosticResults { get; private set; } = string.Empty;

    private InvestigationReport() { }

    public static InvestigationReport Create(Guid requestId, string diagnosticResults)
    {
        return new InvestigationReport
        {
            Id = Guid.NewGuid(),
            RequestId = requestId,
            InvestigatedAt = DateTime.UtcNow,
            DiagnosticResults = diagnosticResults
        };
    }
}
