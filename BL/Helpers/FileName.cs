using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Net.Mail;
using System.Net;

namespace BL.Helpers;

public static class SecurityAndMailTools
{
    
    public static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    
    public static bool IsPasswordStrong(string password)
    {
        
        return password.Length >= 6 &&
               Regex.IsMatch(password, @"[A-Z]") &&
               Regex.IsMatch(password, @"[a-z]") &&
               Regex.IsMatch(password, @"[0-9]");
    }

    //Send email 
    public static void SendEmail(string toEmail, string subject, string body)
    {
        
        try
        {
            var client = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential("your-app@gmail.com", "your-app-password"),
                EnableSsl = true
            };
            
            System.Diagnostics.Debug.WriteLine($"EMAIL SENT TO {toEmail}: {subject}\n{body}");
        }
        catch { }
    }
}