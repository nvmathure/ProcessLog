namespace ProcessLog;

/// <summary>
/// Represents a process log that can contain multiple steps and track overall process status.
/// </summary>
public class ProcessLog : BaseEntry
{
    /// <summary>
    /// Initializes a new instance of the ProcessLog class.
    /// </summary>
    /// <param name="id">Unique identifier for the process.</param>
    /// <param name="name">Name of the process.</param>
    /// <param name="properties">Additional properties for the process.</param>
    /// <param name="inputs">Input parameters for the process.</param>
    /// <param name="outputs">Output results from the process.</param>
    /// <param name="startTime">Timestamp when the process started. Defaults to UTC now if not specified.</param>
    /// <param name="endTime">Timestamp when the process ended.</param>
    /// <param name="identifiers">Additional identifiers associated with the process.</param>
    /// <param name="status">Current status of the process.</param>
    /// <param name="steps">List of steps in the process.</param>
    public ProcessLog(
        string id, 
        string name, 
        Dictionary<string, string>? properties, 
        Dictionary<string, object>? inputs, 
        Dictionary<string, object>? outputs, 
        DateTime? startTime, 
        DateTime? endTime,
        Dictionary<string, string>? identifiers,
        ProcessStatus? status,
        List<Step>? steps) : base(id, name, properties, inputs, outputs, startTime, endTime)
    {
        Identifiers = identifiers ?? [];
        Status = status ?? ProcessStatus.NotStarted;
        Steps = steps ?? [];
    }

    /// <summary>
    /// Gets or sets additional identifiers associated with the process.
    /// </summary>
    public Dictionary<string, string> Identifiers { get; set; }

    /// <summary>
    /// Gets or sets the current status of the process.
    /// </summary>
    public ProcessStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the list of steps in the process.
    /// </summary>
    public List<Step> Steps { get; set; }
}
