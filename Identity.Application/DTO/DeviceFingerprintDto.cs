namespace Identity.Application.DTO;

public class DeviceFingerprintDto
{
    public Guid FingerprintId { get; set; }
    public string Ip { get; set; }
    public string UserAgent { get; set; }

    public DeviceFingerprintDto(Guid fingerprintId, string ip, string userAgent)
    {
        FingerprintId = fingerprintId;
        Ip = ip;
        UserAgent = userAgent;
    }
}