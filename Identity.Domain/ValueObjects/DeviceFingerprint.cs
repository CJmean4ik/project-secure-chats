namespace Identity.Domain.ValueObjects;

//TODO: need implement VO for DeviceFingerprint
public class DeviceFingerprint
{
    public string Fingerprint { get; private set; }
    public string IpAddress   { get; private set; }
    public string UserAgent   { get; private set; }
}