using System;
using System.IO;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Utils
{
	public class ImageUtils
	{
		public static void CreateDirectory(string dirName)
		{
			if (!Directory.Exists(dirName))
			{
				Directory.CreateDirectory(dirName);
			}
		}

		public static Error SaveTextureToFile(Texture2D texture, string fileName)
		{
			try
			{
				byte[] buffer = texture.EncodeToPNG();
				string directoryName = Path.GetDirectoryName(fileName);
				CreateDirectory(directoryName);
				FileStream fileStream = File.Open(fileName, FileMode.Create);
				BinaryWriter binaryWriter = new BinaryWriter(fileStream);
				binaryWriter.Write(buffer);
				fileStream.Close();
			}
			catch (Exception ex)
			{
				return new Error("Could not write the file. " + ex.ToString());
			}
			return null;
		}
	}
}
