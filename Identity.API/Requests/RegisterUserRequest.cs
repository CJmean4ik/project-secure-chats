namespace Identity.API.Requests;

public class RegisterUserRequest
{
    public string? Username            { get; set; }
    public string? Password            { get; set; }
    public string? Email               { get; set; }
    public string? PublicKeyEncryption { get; set; }
    public string? PublicKeySigning    { get; set; }
    public string? FirstName           { get; set; }
    public string? MiddleName          { get; set; }
    public string? LastName            { get; set; }
    public string? Fingerprint         { get; set; }
    public string? IpAddress           { get; set; }
    public string? UserAgent           { get; set; }
}