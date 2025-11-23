using System.ComponentModel.DataAnnotations;
using Identity.Domain.Validations;
using Shared.Abstractions;
using Shared.Result;
using Shared.Extensions;

namespace Identity.Domain.ValueObjects;

public class DeviceFingerprint : ValueObject
{
    [Required(ErrorMessage = "Fingerprint обов'язковий")]
    [StringLength(100, MinimumLength = 10, ErrorMessage = "Fingerprint повинен містити від 10 до 100 символів")]
    public string Fingerprint { get; private set; }

    [Required(ErrorMessage = "IP Address обов'язковий")]
    [IpAddress]
    public string IpAddress { get; private set; }

    [Required(ErrorMessage = "User Agent обов'язковий")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "User Agent повинен містити від 5 до 500 символів")]
    public string UserAgent { get; private set; }

    //For EF
    protected DeviceFingerprint() { }
    
    protected DeviceFingerprint(string fingerprint, string ipAddress, string userAgent)
    {
        Fingerprint = fingerprint;
        IpAddress = ipAddress;
        UserAgent = userAgent;
    }

    public static Result<DeviceFingerprint> Create(string fingerprint, string ipAddress, string userAgent)
    {
        var device = new DeviceFingerprint(fingerprint, ipAddress, userAgent);
        var validationResult = device.ValidateProperties();

        if (validationResult.IsFailure)
            return validationResult.MapTo<DeviceFingerprint>();

        return Result<DeviceFingerprint>.Success(device);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Fingerprint;
        yield return IpAddress;
        yield return UserAgent;
    }
}