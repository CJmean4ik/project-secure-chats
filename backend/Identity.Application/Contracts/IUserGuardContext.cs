using Shared.Result;
using Identity.Application.DTO;

namespace Identity.Application.Contracts;

public interface IUserGuardContext
{
    public Result<DeviceFingerprintDto> GetDeviceFingerprint();
    public Result<Guid> GetCurrentUserId();
    public Result ValidateCsrfToken();
}


