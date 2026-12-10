using System.Security.Cryptography;
using System.Text;

namespace QuanLyBenhNhan.App.Common;

public static class PasswordHasher
{
    public static string Hash(string plainText)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(plainText)));
    }
    
    public static bool Verify(string plainText, string hashed)
    {
        return string.Equals(Hash(plainText), hashed, StringComparison.OrdinalIgnoreCase);
    }
}