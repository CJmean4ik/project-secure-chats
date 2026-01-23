namespace Chat.API.Requests;

public class CreateMessageRequest
{
    public Guid ChatId { get; set; }
    public string CipherText { get; set; }
    public string Nonce { get; set; }
    public string Signature { get; set; }
}