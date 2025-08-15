namespace ProcessLog;

/// <summary>
/// Represents a step within a process, which can contain logs and child steps.
/// </summary>
public class Step : BaseEntry
{
    /// <summary>
    /// Initializes a new instance of the Step class.
    /// </summary>
    /// <param name="id">Unique identifier for the step.</param>
    /// <param name="name">Name of the step.</param>
    /// <param name="properties">Additional properties for the step.</param>
    /// <param name="inputs">Input parameters for the step.</param>
    /// <param name="outputs">Output results from the step.</param>
    /// <param name="startTime">Timestamp when the step started. Defaults to UTC now if not specified.</param>
    /// <param name="endTime">Timestamp when the step ended.</param>
    /// <param name="status">Current status of the step.</param>
    /// <param name="logs">List of log entries for the step.</param>
    /// <param name="children">List of child steps.</param>
    public Step(
        string id, 
        string name, 
        Dictionary<string, string>? properties, 
        Dictionary<string, object>? inputs, 
        Dictionary<string, object>? outputs, 
        DateTime? startTime, 
        DateTime? endTime,
        StepStatus? status,
        List<string>? logs,
        List<Step>? children) : base(id, name, properties, inputs, outputs, startTime, endTime)
    {
        Status = status ?? StepStatus.NotStarted;
        Logs = logs ?? [];
        Children = children;
    }

    /// <summary>
    /// Gets or sets the current status of the step.
    /// </summary>
    public StepStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the list of log entries for this step.
    /// </summary>
    public List<string> Logs { get; set; }

    /// <summary>
    /// Gets or sets the list of child steps.
    /// </summary>
    public List<Step>? Children { get; set; }
}
