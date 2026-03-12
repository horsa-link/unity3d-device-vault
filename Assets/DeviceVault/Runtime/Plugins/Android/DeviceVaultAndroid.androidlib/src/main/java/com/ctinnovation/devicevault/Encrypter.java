package com.ctinnovation.devicevault;

import android.security.keystore.KeyGenParameterSpec;
import android.security.keystore.KeyProperties;
import android.util.Base64;

import java.security.KeyStore;

import javax.crypto.Cipher;
import javax.crypto.KeyGenerator;
import javax.crypto.SecretKey;
import javax.crypto.spec.GCMParameterSpec;

public class Encrypter {
    private static final String ANDROID_KEYSTORE = "AndroidKeyStore";
    private static final String KEY_ALIAS = "UnityAesKey";

    /**
     * Decrypts the {@code dataToDecrypt} via AndroidKeyStore and returns the string representing such decrypted data
     *
     * @param dataToDecrypt The Base64 string that represents the data to decrypt
     * @return the Base64 string that represents the decrypted {@code dataToDecrypt}
     * @throws Exception _
     */
    public static String decrypt(String dataToDecrypt) throws Exception {
        SecretKey key = getOrCreateKey();

        String[] parts = dataToDecrypt.split(":");
        byte[] iv = Base64.decode(parts[0], Base64.NO_WRAP);
        byte[] encryptedBytes = Base64.decode(parts[1], Base64.NO_WRAP);

        Cipher cipher = Cipher.getInstance("AES/GCM/NoPadding");
        cipher.init(
            Cipher.DECRYPT_MODE,
            key,
            new GCMParameterSpec(128, iv)
        );

        byte[] decrypted = cipher.doFinal(encryptedBytes);
        return Base64.encodeToString(decrypted, Base64.NO_WRAP);
    }

    /**
     * Encrypts the {@code dataToEncrypt} via AndroidKeyStore and returns the string representing such encrypted data in the form:<br/>
     * "ivBase64:encryptedDataToEncryptBase64"
     *
     * @param dataToEncrypt The Base64 string that represents the data to encrypt
     * @return the string in the form: "ivBase64:encryptedDataToEncryptBase64" that represents the encrypted {@code dataToEncrypt}
     * @throws Exception _
     */
    public static String encrypt(String dataToEncrypt) throws Exception {
        SecretKey key = getOrCreateKey();

        Cipher cipher = Cipher.getInstance("AES/GCM/NoPadding");
        cipher.init(Cipher.ENCRYPT_MODE, key);

        byte[] plainTextBytes = Base64.decode(dataToEncrypt, Base64.NO_WRAP);
        byte[] iv = cipher.getIV();
        byte[] encryptedBytes = cipher.doFinal(plainTextBytes);

        String ivBase64 = Base64.encodeToString(iv, Base64.NO_WRAP);
        String dataBase64 = Base64.encodeToString(encryptedBytes, Base64.NO_WRAP);

        return ivBase64 + ":" + dataBase64;
    }

    /**
     * Gets or creates the key in the AndroidKeystore to use for (de)encryption operations
     *
     * @return the key in the AndroidKeyStore
     * @throws Exception _
     */
    private static SecretKey getOrCreateKey() throws Exception {
        KeyStore keyStore = KeyStore.getInstance(ANDROID_KEYSTORE);
        keyStore.load(null);

        if (!keyStore.containsAlias(KEY_ALIAS)) {
            KeyGenParameterSpec spec =
                new KeyGenParameterSpec.Builder(
                    KEY_ALIAS,
                    KeyProperties.PURPOSE_ENCRYPT | KeyProperties.PURPOSE_DECRYPT
                )
                .setBlockModes(KeyProperties.BLOCK_MODE_GCM)
                .setEncryptionPaddings(KeyProperties.ENCRYPTION_PADDING_NONE)
                .setRandomizedEncryptionRequired(true)
                .build();

            KeyGenerator keyGenerator = KeyGenerator.getInstance(KeyProperties.KEY_ALGORITHM_AES, ANDROID_KEYSTORE);
            keyGenerator.init(spec);
            return keyGenerator.generateKey();
        }

        return (SecretKey) keyStore.getKey(KEY_ALIAS, null);
    }
}