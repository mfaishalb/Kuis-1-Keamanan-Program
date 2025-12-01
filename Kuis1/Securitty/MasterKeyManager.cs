using System;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace Kuis1.Security
{
	public static class MasterKeyManager
	{
		private static readonly string KeyFilePath =
			Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "masterkey.bin");

		public static byte[] GetOrCreateMasterKey()
		{
			if (File.Exists(KeyFilePath))
			{
				byte[] protectedKey = File.ReadAllBytes(KeyFilePath);
				return ProtectedData.Unprotect(
					protectedKey,
					optionalEntropy: null,
					scope: DataProtectionScope.CurrentUser);
			}

			// generate random 256-bit key
			byte[] key = new byte[32];
			RandomNumberGenerator.Fill(key);

			byte[] protectedKeyNew = ProtectedData.Protect(
				key,
				optionalEntropy: null,
				scope: DataProtectionScope.CurrentUser);

			File.WriteAllBytes(KeyFilePath, protectedKeyNew);
			return key;
		}
	}
}