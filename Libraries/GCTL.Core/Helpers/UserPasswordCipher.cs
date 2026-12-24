using System.Security.Cryptography;
using System.Text;

namespace GCTL.Core.Helpers
{
    /// <summary>
    /// Reversible authenticated encryption (AES-256-GCM) for user passwords.
    /// Stores values with a versioned prefix (<c>GCM:v1:</c>) so Admin can view
    /// passwords in UserAccess while keeping database values encrypted and tamper-evident.
    /// </summary>
    public static class UserPasswordCipher
    {
        private const string Version1Prefix = "GCM:v1:";
        private const int NonceSize = 12;
        private const int TagSize = 16;

        // 256-bit key derived via SHA-256 from an application secret passphrase.
        private static readonly byte[] KeyV1 = SHA256.HashData(
            Encoding.UTF8.GetBytes("GCTL.Formosa.2026!UserPw#Aes256Gcm$KeyV1_9f4c8a1e7b3d2056"));

        /// <summary>
        /// Returns true if the stored password value uses the <c>GCM:v1:</c> format.
        /// </summary>
        public static bool IsEncryptedFormat(string? storedValue)
        {
            return !string.IsNullOrEmpty(storedValue) &&
                   storedValue.StartsWith(Version1Prefix, StringComparison.Ordinal);
        }

        /// <summary>
        /// Encrypts a plaintext password using AES-256-GCM with a fresh random 12-byte nonce.
        /// </summary>
        public static string Encrypt(string plainText)
        {
            ArgumentNullException.ThrowIfNull(plainText);

            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] payload = new byte[NonceSize + TagSize + plainBytes.Length];

            Span<byte> nonce = payload.AsSpan(0, NonceSize);
            Span<byte> tag = payload.AsSpan(NonceSize, TagSize);
            Span<byte> cipherText = payload.AsSpan(NonceSize + TagSize, plainBytes.Length);

            RandomNumberGenerator.Fill(nonce);

            using var aes = new AesGcm(KeyV1, TagSize);
            aes.Encrypt(nonce, plainBytes, cipherText, tag);

            return Version1Prefix + Convert.ToBase64String(payload);
        }

        /// <summary>
        /// Attempts to decrypt a <c>GCM:v1:</c> stored password.
        /// Returns false for unmigrated hashes, legacy values, or tampered payloads.
        /// </summary>
        public static bool TryDecrypt(string? storedValue, out string plainText)
        {
            plainText = string.Empty;

            if (!IsEncryptedFormat(storedValue))
                return false;

            try
            {
                byte[] payload = Convert.FromBase64String(storedValue![Version1Prefix.Length..]);
                if (payload.Length < NonceSize + TagSize)
                    return false;

                ReadOnlySpan<byte> nonce = payload.AsSpan(0, NonceSize);
                ReadOnlySpan<byte> tag = payload.AsSpan(NonceSize, TagSize);
                ReadOnlySpan<byte> cipherText = payload.AsSpan(NonceSize + TagSize);

                byte[] plainBytes = new byte[cipherText.Length];
                using var aes = new AesGcm(KeyV1, TagSize);
                aes.Decrypt(nonce, cipherText, tag, plainBytes);

                plainText = Encoding.UTF8.GetString(plainBytes);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
            catch (CryptographicException)
            {
                return false;
            }
        }

        /// <summary>
        /// Decrypts a <c>GCM:v1:</c> stored password, or returns <see cref="string.Empty"/>
        /// if the stored value is empty or in an unmigrated format.
        /// </summary>
        public static string DecryptOrEmpty(string? storedValue)
        {
            return TryDecrypt(storedValue, out var plainText) ? plainText : string.Empty;
        }

        /// <summary>
        /// Verifies a plaintext password against a <c>GCM:v1:</c> stored password
        /// using constant-time byte comparison.
        /// </summary>
        public static bool Verify(string? storedValue, string? plainText)
        {
            if (plainText is null || !TryDecrypt(storedValue, out var decrypted))
                return false;

            byte[] a = Encoding.UTF8.GetBytes(decrypted);
            byte[] b = Encoding.UTF8.GetBytes(plainText);
            return CryptographicOperations.FixedTimeEquals(a, b);
        }
    }
}
