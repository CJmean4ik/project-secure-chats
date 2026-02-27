using Identity.Application.Contracts;
using Identity.Application.DTO;
using Identity.Infrastructure.Guards;
using Shared.Extensions;
using Shared.Result;

namespace Identity.Application.Services;

public class UserGuardContextService : IUserGuardContext
{
    private readonly UserGuard _userGuard;
    
    public UserGuardContextService(UserGuard userGuard)
    {
        _userGuard = userGuard;
    }

    public Result<DeviceFingerprintDto> GetDeviceFingerprint()
    {
        var result = _userGuard.GetCurrentUserDeviceFingerprint();
        if (result.IsFailure) return result.MapTo<DeviceFingerprintDto>();
        
        var deviceFingerprint = result.Value!;
        var deviceFingerprintDto = new DeviceFingerprintDto(deviceFingerprint.Fingerprint, deviceFingerprint.IpAddress, deviceFingerprint.UserAgent); 
        return Result<DeviceFingerprintDto>.Success(deviceFingerprintDto);
    }

    public Result<Guid> GetCurrentUserId()
    {
        var result = _userGuard.GetCurrentUserId();
        return result;
    }

    public Result ValidateCsrfToken()
    {
        return _userGuard.ValidateCsrfToken();
    }
}