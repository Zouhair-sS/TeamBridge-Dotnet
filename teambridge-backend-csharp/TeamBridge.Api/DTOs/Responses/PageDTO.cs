namespace TeamBridge.Api.DTOs.Responses;

public class PageDTO<T>
{
    public List<T> Content { get; set; } = [];
    public int Number { get; set; }
    public int Size { get; set; }
    public int TotalElements { get; set; }
    public int TotalPages { get; set; }
    public bool First => Number == 0;
    public bool Last => Number >= TotalPages - 1;
}
