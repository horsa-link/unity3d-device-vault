using DeviceVault;
using NUnit.Framework;

namespace Tests.PlayMode.DeviceVault
{
    public class EncryptingTest
    {
        private const string PLAIN_STRING = @"{
            ""firstName"": ""John"",
            ""lastName"": ""Doe"",
            ""age"": 30,
            ""isEmployee"": true,
            ""skills"": [""JavaScript"", ""Python"", ""SQL""],
            ""address"": {
                ""street"": ""123 Main St"",
                ""city"": ""Anytown""
            },
            ""car"": null
        }";

#if UNITY_STANDALONE_WIN || UNITY_EDITOR
        [TestCase(PLAIN_STRING)]
        public void EncryptAndDecrypt(string expected)
        {
            Encrypter encrypter = Encrypting.Current;

            string encryptedPlainString = encrypter.EncryptFromPlainString(expected);
            string actual = encrypter.DecryptIntoPlainString(encryptedPlainString);
            
            Assert.AreEqual(expected, actual);
        }
#endif
    }
}