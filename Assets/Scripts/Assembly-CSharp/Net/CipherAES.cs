using System.Security.Cryptography;
using System.Text;
using MAI2.Util;

namespace Net
{
	internal class CipherAES : Singleton<CipherAES>
	{
		private static readonly int BLOCK_SIZE = 128;

		private static readonly int KEY_SIZE = 256;

		private static readonly string AesKey = null; // Not distributed.

		private static readonly string AesIV = null; // Not distributed.

		public static byte[] Encrypt(byte[] data)
		{
			using AesManaged aesManaged = new AesManaged();
			aesManaged.KeySize = KEY_SIZE;
			aesManaged.BlockSize = BLOCK_SIZE;
			aesManaged.Mode = CipherMode.CBC;
			aesManaged.Key = Encoding.UTF8.GetBytes(AesKey);
			aesManaged.IV = Encoding.UTF8.GetBytes(AesIV);
			aesManaged.Padding = PaddingMode.PKCS7;
			return aesManaged.CreateEncryptor().TransformFinalBlock(data, 0, data.Length);
		}

		public static byte[] Decrypt(byte[] encryptData)
		{
			using AesManaged aesManaged = new AesManaged();
			aesManaged.KeySize = KEY_SIZE;
			aesManaged.BlockSize = BLOCK_SIZE;
			aesManaged.Mode = CipherMode.CBC;
			aesManaged.Key = Encoding.UTF8.GetBytes(AesKey);
			aesManaged.IV = Encoding.UTF8.GetBytes(AesIV);
			aesManaged.Padding = PaddingMode.PKCS7;
			return aesManaged.CreateDecryptor().TransformFinalBlock(encryptData, 0, encryptData.Length);
		}
	}
}
