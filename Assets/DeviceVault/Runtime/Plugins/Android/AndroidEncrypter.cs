#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using System.Text;
using UnityEngine;

namespace DeviceVault.Android
{
    public class AndroidEncrypter : Encrypter, IDisposable
    {
        private AndroidJavaClass _aarModule;

        internal AndroidEncrypter()
        {
            if (Application.platform == RuntimePlatform.Android)
            {
                _aarModule = new AndroidJavaClass("com.ctinnovation.devicevault.Encrypter");
            }
        }

        /// <inheritdoc/>
        public override string DecryptIntoPlainString(string dataToDecrypt)
        {
            if (string.IsNullOrEmpty(dataToDecrypt)) return dataToDecrypt;

            string decryptedInBase64String = DecryptIntoBase64String(dataToDecrypt);

            var decryptedInBase64StringInBytes = Convert.FromBase64String(decryptedInBase64String);
            var plainString = Encoding.UTF8.GetString(decryptedInBase64StringInBytes);

            return plainString;
        }

        /// <inheritdoc/>
        public override string DecryptIntoBase64String(string dataToDecrypt)
        {
            if (Application.platform != RuntimePlatform.Android) return dataToDecrypt;
            if (string.IsNullOrEmpty(dataToDecrypt)) return dataToDecrypt;

            string decryptedInBase64String = _aarModule.CallStatic<string>("decrypt", dataToDecrypt);

            return decryptedInBase64String;
        }

        /// <inheritdoc/>
        public override string EncryptFromPlainString(string dataToEncrypt)
        {
            if (string.IsNullOrEmpty(dataToEncrypt)) return dataToEncrypt;

            byte[] plainStringInBytes = Encoding.UTF8.GetBytes(dataToEncrypt);
            string plainStringInBase64String = Convert.ToBase64String(plainStringInBytes);

            return EncryptFromBase64String(plainStringInBase64String);
        }

        /// <inheritdoc/>
        public override string EncryptFromBase64String(string dataToEncrypt)
        {
            if (Application.platform != RuntimePlatform.Android) return dataToEncrypt;
            if (string.IsNullOrEmpty(dataToEncrypt)) return dataToEncrypt;

            string encryptedInBase64String = _aarModule.CallStatic<string>("encrypt", dataToEncrypt);

            return encryptedInBase64String;
        }

        public void Dispose() => _aarModule?.Dispose();
    }
}
#endif