using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public static class CryptoUtils {
    private static readonly string encryptionKeyBase64 = "i3WS7HuYiCZABoMIp8x4QaNQOFCHX8Xe1bzXa2i8M8U="; // 32 bytes = 44 caracteres base64
    private static readonly string ivBase64 = "QHuAIc1Z4HToraLvgC7L2w=="; // 16 bytes = 24 caracteres base64

    public static string Encrypt(string plainText) {
        byte[] keyBytes = Convert.FromBase64String(encryptionKeyBase64);
        byte[] ivBytes = Convert.FromBase64String(ivBase64);
        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

        using (Aes aes = Aes.Create()) {
            aes.Key = keyBytes;
            aes.IV = ivBytes;
            aes.Mode = CipherMode.CBC;

            using MemoryStream ms = new MemoryStream();
            using CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write);
            cs.Write(plainBytes, 0, plainBytes.Length);
            cs.FlushFinalBlock();
            return Convert.ToBase64String(ms.ToArray());
        }
    }

    public static string Decrypt(string encryptedText) {
        byte[] keyBytes = Convert.FromBase64String(encryptionKeyBase64);
        byte[] ivBytes = Convert.FromBase64String(ivBase64);
        byte[] encryptedBytes = Convert.FromBase64String(encryptedText);

        using (Aes aes = Aes.Create()) {
            aes.Key = keyBytes;
            aes.IV = ivBytes;
            aes.Mode = CipherMode.CBC;

            using MemoryStream ms = new MemoryStream();
            using CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write);
            cs.Write(encryptedBytes, 0, encryptedBytes.Length);
            cs.FlushFinalBlock();
            return Encoding.UTF8.GetString(ms.ToArray());
        }
    }
}