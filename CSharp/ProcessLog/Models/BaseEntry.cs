namespace ProcessLog;

/// <summary>
/// Base class for process log entries. Provides common properties for both processes and steps.
/// </summary>
public abstract class BaseEntry
{
    /// <summary>
    /// Initializes a new instance of the BaseEntry class.
    /// </summary>
    /// <param name="id">Unique identifier for the entry.</param>
    /// <param name="name">Name of the entry.</param>
    /// <param name="properties">Additional properties for the entry.</param>
    /// <param name="inputs">Input parameters for the entry.</param>
    /// <param name="outputs">Output results from the entry.</param>
    /// <param name="startTime">Timestamp when the entry started. Defaults to UTC now if not specified.</param>
    /// <param name="endTime">Timestamp when the entry ended.</param>
    /// <exception cref="ArgumentException">Thrown when id or name is null or whitespace.</exception>
    protected BaseEntry(
        string id, 
        string name, 
        Dictionary<string, string>? properties, 
        Dictionary<string, object>? inputs, 
        Dictionary<string, object>? outputs, 
        DateTime? startTime, 
        DateTime? endTime)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id, nameof(id));
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
        
        Id = id;
        Name = name;
        Properties = properties ?? [];
        Inputs = inputs ?? [];
        Outputs = outputs ?? [];
        StartTime = startTime ?? DateTime.UtcNow;
        EndTime = endTime;
    }

    /// <summary>
    /// Gets the unique identifier for the entry.
    /// </summary>
    public string Id { get; }

    /// <summary>
    /// Gets the name of the entry.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets or sets additional properties for the entry.
    /// </summary>
    public Dictionary<string, string> Properties { get; set; }

    /// <summary>
    /// Gets or sets input parameters for the entry.
    /// </summary>
    public Dictionary<string, object> Inputs { get; set; }

    /// <summary>
    /// Gets or sets output results from the entry.
    /// </summary>
    public Dictionary<string, object> Outputs { get; set; }

    /// <summary>
    /// Gets the timestamp when the entry started.
    /// </summary>
    public DateTime StartTime { get; }

    /// <summary>
    /// Gets or sets the timestamp when the entry ended.
    /// </summary>
    public DateTime? EndTime { get; set; }
}