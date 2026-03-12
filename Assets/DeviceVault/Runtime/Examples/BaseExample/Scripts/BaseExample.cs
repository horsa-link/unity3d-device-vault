using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeviceVault.Examples
{
    internal class BaseExample : MonoBehaviour
    {
        [SerializeField] private GameObject textContainer;
        [SerializeField] private TMP_InputField decryptedField;
        [SerializeField] private TMP_InputField encryptedField;
        [SerializeField] private Button encryptButton;
        [SerializeField] private Button decryptButton;
        [SerializeField] private Button resetButton;
        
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

        private Encrypter _encrypter;
        private bool _firstTime = true;
        private bool _isPortrait = false;

        private void Awake()
        {
            _encrypter = Encrypting.Current;
        }

        private void OnEnable()
        {
            encryptButton.onClick.AddListener(OnEncryptButton);
            decryptButton.onClick.AddListener(OnDecryptButton);
            resetButton.onClick.AddListener(OnResetButton);
        }

        private void OnDisable()
        {
            encryptButton.onClick.RemoveListener(OnEncryptButton);
            decryptButton.onClick.RemoveListener(OnDecryptButton);
            resetButton.onClick.RemoveListener(OnResetButton);
        }

        private void Update()
        {
            if (_firstTime
                || (_isPortrait && IsLandscape())
                || (!_isPortrait && IsPortrait()))
            {
                _firstTime = false;
                _isPortrait = IsPortrait();
                _ = StartCoroutine(OnScreenOrientationChanged());
            }
        }

        private bool IsPortrait() => Screen.width < Screen.height;

        private bool IsLandscape() => !IsPortrait();

        private IEnumerator OnScreenOrientationChanged()
        {
            yield return null;

            if (_isPortrait)
            {
                var rt = decryptedField.transform as RectTransform;
                var parentSize = (rt.parent as RectTransform).sizeDelta;
                rt.SetLeft(0f);
                rt.SetTop(0f);
                rt.SetRight(0f);
                rt.SetBottom((parentSize.y / 2.0f) + 6f);

                rt = encryptedField.transform as RectTransform;
                rt.SetLeft(0f);
                rt.SetTop((parentSize.y / 2.0f) + 6f);
                rt.SetRight(0f);
                rt.SetBottom(0f);
            }
            else
            {
                var rt = decryptedField.transform as RectTransform;
                var parentSize = (rt.parent as RectTransform).sizeDelta;
                rt.SetLeft(0f);
                rt.SetTop(0f);
                rt.SetRight((parentSize.x / 2.0f) + 6f);
                rt.SetBottom(0f);

                rt = encryptedField.transform as RectTransform;
                rt.SetLeft((parentSize.x / 2.0f) + 6f);
                rt.SetTop(0f);
                rt.SetRight(0f);
                rt.SetBottom(0f);
            }
        }

        private void OnEncryptButton()
        {
            string encrypted = _encrypter.EncryptFromPlainString(decryptedField.text);
            encryptedField.text = encrypted;
        }

        private void OnDecryptButton()
        {
            string decrypted = _encrypter.DecryptIntoPlainString(encryptedField.text);
            decryptedField.text = decrypted;
        }

        private void OnResetButton()
        {
            decryptedField.text = PLAIN_STRING;
            encryptedField.text = string.Empty;
        }
    }
}