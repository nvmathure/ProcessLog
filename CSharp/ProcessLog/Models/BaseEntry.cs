namespace ProcessLog;

public class BaseEntry
{
    public string Id { get; set; }
    public string Name { get; set; }
    public Dictionary<string, string> Properties { get; set; }
    public Dictionary<string, object> Inputs { get; set; }
    public Dictionary<string, object> Outputs { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}