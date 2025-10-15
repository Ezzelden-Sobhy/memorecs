namespace Application.ViewModels;

public class Result
{
    public bool Succeeded { get; set; }
    public string? Error { get; set; }
}


public class Result<T> : Result
{
    public T? Data { get; set; }
}
