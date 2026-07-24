namespace SIGT.Municipal.Core.Entities.CustomEntities;

public class ApiResponse<T>
{
    public bool Succeeded { get; set; }
    public List<Message> Messages { get; set; } = new();
    public T? Data { get; set; }
    public int StatusCode { get; set; }
}
