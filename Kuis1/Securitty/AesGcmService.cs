using System;
using System.Security.Cryptography;
using System.Text;

namespace Kuis1.Security
{
	public class AesGcmService
	{
		private readonly byte[] _key;
		private const int TagSizeInBytes = 16; // 128-bit tag

		public AesGcmService(byte[] key)
		{
			if (key == null || key.Length != 32)
				throw new ArgumentException("Key must be 256-bit", nameof(key));
			_key = key;
		}

		public (string CiphertextBase64, string NonceBase64, string TagBase64) Encrypt(string plaintext)
		{
			byte[] nonce = new byte[12]; // 96-bit nonce
			RandomNumberGenerator.Fill(nonce);

			byte[] plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
			byte[] ciphertext = new byte[plaintextBytes.Length];
			byte[] tag = new byte[TagSizeInBytes];

			using var aesGcm = new AesGcm(_key, TagSizeInBytes);
			aesGcm.Encrypt(nonce, plaintextBytes, ciphertext, tag);

			return (
				Convert.ToBase64String(ciphertext),
				Convert.ToBase64String(nonce),
				Convert.ToBase64String(tag)
			);
		}

		public string Decrypt(string ciphertextBase64, string nonceBase64, string tagBase64)
		{
			byte[] nonce = Convert.FromBase64String(nonceBase64);
			byte[] ciphertext = Convert.FromBase64String(ciphertextBase64);
			byte[] tag = Convert.FromBase64String(tagBase64);
			byte[] plaintext = new byte[ciphertext.Length];

			using var aesGcm = new AesGcm(_key, TagSizeInBytes);

			aesGcm.Decrypt(nonce, ciphertext, tag, plaintext);

			return Encoding.UTF8.GetString(plaintext);
		}
	}
}
