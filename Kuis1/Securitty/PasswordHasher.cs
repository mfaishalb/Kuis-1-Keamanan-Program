using System;
using System.Security.Cryptography;
using System.Text;

namespace Kuis1.Security
{
	public class PasswordHasher
	{
		public static (string SaltBase64, string HashBase64) HashPassword(string password)
		{
			// generate random salt
			byte[] salt = new byte[16];
			RandomNumberGenerator.Fill(salt);

			byte[] hash = ComputeSha256(password, salt);
			return (Convert.ToBase64String(salt), Convert.ToBase64String(hash));
		}

		public static bool VerifyPassword(string password, string saltBase64, string hashBase64)
		{
			byte[] salt = Convert.FromBase64String(saltBase64);
			byte[] expectedHash = Convert.FromBase64String(hashBase64);

			byte[] actualHash = ComputeSha256(password, salt);
			return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
		}

		private static byte[] ComputeSha256(string password, byte[] salt)
		{
			using var sha = SHA256.Create();
			byte[] pwdBytes = Encoding.UTF8.GetBytes(password);
			byte[] data = new byte[salt.Length + pwdBytes.Length];

			Buffer.BlockCopy(salt, 0, data, 0, salt.Length);
			Buffer.BlockCopy(pwdBytes, 0, data, salt.Length, pwdBytes.Length);

			return sha.ComputeHash(data);
		}
	}
}
