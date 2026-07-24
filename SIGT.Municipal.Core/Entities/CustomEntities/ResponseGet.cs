namespace SIGT.Municipal.Core.Entities.CustomEntities;

public class ResponseGet<T> : ApiResponse<T>
{
    public ResponseGet() { }
    public ResponseGet(T data, string message)
    {
        Succeeded = true;
        Data = data;
        StatusCode = 200;
        Messages.Add(Message.Ok(message));
    }
}
