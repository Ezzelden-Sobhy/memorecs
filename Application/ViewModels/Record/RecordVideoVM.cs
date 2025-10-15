namespace Application.ViewModels.Record;

public class RecordVideoVM
{
    
    public int Id { get; set; }

    public string? Image { get; set; }
    public string? Video { get; set; }
    public string? CompressedVideo { get; set; }

    public int? DisplayOrder { get; set; }

}

public class RecordVideoOrderVM
{
    
    public int Id { get; set; }

    public int? order { get; set; }

}