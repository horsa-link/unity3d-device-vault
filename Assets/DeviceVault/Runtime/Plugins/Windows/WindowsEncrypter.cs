using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace DeviceVault.Windows
{
    public class WindowsEncrypter : Encrypter
    {
        internal WindowsEncrypter() { }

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
            if (string.IsNullOrEmpty(dataToDecrypt)) return dataToDecrypt;

            byte[] encryptedInBase64StringInBytes = Convert.FromBase64String(dataToDecrypt);
            byte[] decryptedInBase64StringInBytes = Decrypt(encryptedInBase64StringInBytes);
            string decryptedInBase64String = Convert.ToBase64String(decryptedInBase64StringInBytes);

            return decryptedInBase64String;
        }

        private byte[] Decrypt(byte[] dataToDecrypt)
        {
            if (dataToDecrypt == null || dataToDecrypt.Length <= 0) return dataToDecrypt;

            byte[] decryptedBlob = ProtectedData.Unprotect(
                dataToDecrypt,
                null,
                DataProtectionScope.CurrentUser);

            return decryptedBlob;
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
            if (string.IsNullOrEmpty(dataToEncrypt)) return dataToEncrypt;

            byte[] plainStringInBase64StringInBytes = Convert.FromBase64String(dataToEncrypt);
            byte[] encryptedInBase64StringInBytes = Encrypt(plainStringInBase64StringInBytes);
            string encryptedInBase64String = Convert.ToBase64String(encryptedInBase64StringInBytes);

            return encryptedInBase64String;
        }

        private byte[] Encrypt(byte[] dataToEncrypt)
        {
            if (dataToEncrypt == null || dataToEncrypt.Length <= 0) return dataToEncrypt;

            byte[] encryptedBlob = ProtectedData.Protect(
                dataToEncrypt,
                null,
                DataProtectionScope.CurrentUser);

            return encryptedBlob;
        }
    }
}