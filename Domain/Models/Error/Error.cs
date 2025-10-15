using Domain.Models.Base;

namespace Domain.Models.Error;

public class Error: EntityBase<int>
{
    public string? Path { get; set; }
    public int? HResult { get; set; }
    public string? Message { get; set; }
    public string? HelpLink { get; set; }
    public string? Source { get; set; }
    public string? StackTrace { get; set; }
    public string? IpAddress { get; set; }

}