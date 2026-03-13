#if UNITY_ANDROID && !UNITY_EDITOR
using DeviceVault.Android;
#else
using DeviceVault.Windows;
#endif

namespace DeviceVault
{
    public class Encrypting
    {
        public static Encrypter Current { get; private set; } =
#if UNITY_ANDROID && !UNITY_EDITOR
            new AndroidEncrypter();
#else
            new WindowsEncrypter();
#endif
    }
}