using SIGT.Municipal.Core.Enums;

namespace SIGT.Municipal.Core.Entities.CustomEntities;

public class Message
{
    public MessageType Type { get; set; }
    public string Description { get; set; } = string.Empty;

    public Message() { }
    public Message(MessageType type, string description)
    {
        Type = type;
        Description = description;
    }

    public static Message Ok(string description) => new(MessageType.Success, description);
    public static Message Info(string description) => new(MessageType.Info, description);
    public static Message Warn(string description) => new(MessageType.Warning, description);
    public static Message Error(string description) => new(MessageType.Error, description);
}
