using System.Collections.Generic;

namespace ProcessLog;

public class ProcessLog : BaseEntry
{
    public Dictionary<string, string> Identifiers { get; set; }
    public WorkflowStatus Status { get; set; }
    public List<Step> Steps { get; set; }
}
