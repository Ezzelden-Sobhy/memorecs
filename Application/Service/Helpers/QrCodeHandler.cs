using System.Security.Cryptography;
using System.Text;
using Application.ViewModels.QRCodeParameters;
using Newtonsoft.Json;
using QRCoder;

namespace Application.Service.Helpers;

public class QrCodeHandler
{
    private const string SecretKey = "ygUWvQzG7zB1ERGJ";
    private const string InitializationVector = "ogecbksVqA88yHYB";
   
    public static string? GenerateSecureQrCode( string uniqueIdentifier)
    {
        try
        {
        
            // Encrypt data
            byte[] encryptedData = EncryptData(uniqueIdentifier);

            using (MemoryStream sm = new MemoryStream())
            {
                QRCodeGenerator qRCodeGenerator = new QRCodeGenerator();
                QRCodeData qRCodeData = qRCodeGenerator.CreateQrCode(Convert.ToBase64String(encryptedData), QRCodeGenerator.ECCLevel.Q);
                var qrCode = new SvgQRCode(qRCodeData);
                return qrCode.GetGraphic(10);
            }

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        return null;
    }
    
    
    public static string? GenerateSecureToken(string uniqueIdentifier)
    {
        try
        {
            // Encrypt data
            byte[] encryptedData = EncryptData(uniqueIdentifier);

            return Convert.ToBase64String(encryptedData);

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        return null;
    }

    private static byte[] EncryptData(string data)
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = Encoding.UTF8.GetBytes(SecretKey);
            aesAlg.IV = Encoding.UTF8.GetBytes(InitializationVector);

            ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

            byte[] encryptedData = encryptor.TransformFinalBlock(Encoding.UTF8.GetBytes(data), 0, data.Length);

            return encryptedData;
        }
    }
    public static string DecryptQrCode(string encryptedData)
    {
        try
        {
            // Decode the Base64 string
            byte[] encryptedBytes = Convert.FromBase64String(encryptedData);

            // Decrypt data
            byte[] decryptedBytes = DecryptData(encryptedBytes);

            // Convert decrypted bytes to string
            string decryptedData = Encoding.UTF8.GetString(decryptedBytes);

            return decryptedData;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }
    private static byte[] DecryptData(byte[] encryptedBytes)
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = Encoding.UTF8.GetBytes(SecretKey);
            aesAlg.IV = Encoding.UTF8.GetBytes(InitializationVector);

            ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

            byte[] decryptedData = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);

            return decryptedData;
        }
    }
}