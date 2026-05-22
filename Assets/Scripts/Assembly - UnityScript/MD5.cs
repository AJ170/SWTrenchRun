using Boo.Lang.Runtime;
using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

[Serializable]
public class MD5 : MonoBehaviour
{
	public static string Md5Sum(string strToEncrypt)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		byte[] bytes = uTF8Encoding.GetBytes(strToEncrypt);
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		byte[] array = mD5CryptoServiceProvider.ComputeHash(bytes);
		string text = string.Empty;
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			string lhs = text;
			byte[] array2 = array;
			text = lhs + Convert.ToString(array2[RuntimeServices.NormalizeArrayIndex(array2, i)], 16).PadLeft(2, "0"[0]);
		}
		return text.PadLeft(32, "0"[0]);
	}

	public void Main()
	{
	}
}
