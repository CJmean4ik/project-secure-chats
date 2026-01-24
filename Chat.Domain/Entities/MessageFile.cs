using Shared.Abstractions;

namespace Chat.Domain.Entities;

public class MessageFile : Entity
{
    public string CipherText { get; set; }
    public string Nonce { get; set; }
    public string Tag { get; set; }
    public long Size { get; set; }
    public string Mime { get; set; }
}