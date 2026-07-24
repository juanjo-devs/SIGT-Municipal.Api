namespace SIGT.Municipal.Core.Entities.CustomEntities;

public class ResponsePost<T> : ApiResponse<T>
{
    public ResponsePost() { }
    public ResponsePost(T data, string message)
    {
        Succeeded = true;
        Data = data;
        StatusCode = 200;
        Messages.Add(Message.Ok(message));
    }
}

public class ResponsePostDetail<T>
{
    public bool Succeeded { get; set; }
    public List<Message> Messages { get; set; } = new();
    public T? Data { get; set; }
    public int Process { get; set; }
    public int RowsAffected { get; set; }
    public object? GeneratedId { get; set; }
}
