using System.Collections.Generic;

namespace ProcessLog;

public class BaseStep : BaseEntry
{
    public StepStatus Status { get; set; }
    public List<string> Logs { get; set; }
}
