namespace DeviceVault
{
    public abstract class Encrypter
    {
        /// <summary>
        /// Accepts <paramref name="dataToDecrypt"/> in Base64 format,<br/>
        /// decrypts it using the platform-specific secure vault system,<br/>
        /// and returns the decrypted data as a UTF‑8 string.
        /// </summary>
        /// <param name="dataToDecrypt">The Base64-encoded data to decrypt.</param>
        /// <returns>The decrypted data, encoded in UTF‑8.</returns>
        public abstract string DecryptIntoPlainString(string dataToDecrypt);

        /// <summary>
        /// Accepts <paramref name="dataToDecrypt"/> in Base64 format,<br/>
        /// decrypts it using the platform-specific secure vault system,<br/>
        /// and returns the decrypted data in Base64 format.
        /// </summary>
        /// <param name="dataToDecrypt">The Base64-encoded data to decrypt.</param>
        /// <returns>The decrypted data, encoded in Base64.</returns>
        public abstract string DecryptIntoBase64String(string dataToDecrypt);

        /// <summary>
        /// Accepts <paramref name="dataToEncrypt"/> as a UTF‑8 string,<br/>
        /// converts it to Base64,<br/>
        /// encrypts it using the platform-specific secure vault system,<br/>
        /// and returns the encrypted data in Base64 format.
        /// </summary>
        /// <param name="dataToEncrypt">The UTF‑8 string to encrypt.</param>
        /// <returns>The encrypted data, encoded in Base64.</returns>
        public abstract string EncryptFromPlainString(string dataToEncrypt);

        /// <summary>
        /// Accepts <paramref name="dataToEncrypt"/> in Base64 format,<br/>
        /// encrypts it using the platform-specific secure vault system,<br/>
        /// and returns the encrypted data in Base64 format.
        /// </summary>
        /// <param name="dataToEncrypt">The Base64-encoded data to encrypt.</param>
        /// <returns>The encrypted data, encoded in Base64.</returns>
        public abstract string EncryptFromBase64String(string dataToEncrypt);
    }
}