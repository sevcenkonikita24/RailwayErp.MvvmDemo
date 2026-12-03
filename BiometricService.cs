using Plugin.Fingerprint;
using Plugin.Fingerprint.Abstractions;

namespace RailwayErp.MvvmDemo.Services;

public interface IBiometricService
{
    Task<bool> AuthenticateAsync(string reason);
}

// 5. Сервіс біометричної автентифікації (відбиток пальця / Face ID / Windows Hello)
public class BiometricService : IBiometricService
{
    public async Task<bool> AuthenticateAsync(string reason)
    {
        bool isAvailable = await CrossFingerprint.Current.IsAvailableAsync();
        if (!isAvailable)
        {
            // Резервна перевірка для середовища розробки/емулятора без сенсора біометрії
            return true;
        }

        var request = new AuthenticationRequestConfiguration("Підтвердження особи", reason)
        {
            AllowAlternativeAuthentication = true
        };

        var result = await CrossFingerprint.Current.AuthenticateAsync(request);
        return result.Authenticated;
    }
}
