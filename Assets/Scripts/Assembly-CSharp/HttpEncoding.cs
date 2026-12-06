using System;
using Ionic.Zlib;

public static class HttpEncoding
{
	public const string Deflate = "deflate";

	public const string Gzip = "gzip";

	public static readonly string[] CompressedEncodings = new string[2] { "deflate", "gzip" };

	public static string DefaultBodyCompression = "gzip";

	public static bool IsCompressed(string enc)
	{
		return enc == "deflate" || enc == "gzip";
	}

	public static byte[] Encode(byte[] data, string enc)
	{
		if (string.IsNullOrEmpty(enc))
		{
			return data;
		}
		if (enc == "deflate")
		{
			return DeflateStream.CompressBuffer(data);
		}
		if (enc == "gzip")
		{
			return GZipStream.CompressBuffer(data);
		}
		throw new InvalidOperationException("Unknown encoding.");
	}

	public static byte[] Decode(byte[] data, string enc)
	{
		if (string.IsNullOrEmpty(enc))
		{
			return data;
		}
		if (enc == "deflate")
		{
			return DeflateStream.UncompressBuffer(data);
		}
		if (enc == "gzip")
		{
			return GZipStream.UncompressBuffer(data);
		}
		throw new InvalidOperationException("Unknown encoding.");
	}
}
