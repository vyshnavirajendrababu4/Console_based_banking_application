using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

//Author: Kithmini De Silva - S4116079
//References: Dealing with passwords PDF in Assignment Specification
public static class PasswordUtil
{
    public static SecureString ReadPassword()
    {
        var password = new SecureString();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
                break;

            if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                password.RemoveAt(password.Length - 1);
                Console.Write("\b \b");
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.AppendChar(key.KeyChar);
                Console.Write("*");
            }
        }
        Console.WriteLine();
        password.MakeReadOnly();
        return password;
    }

    public static bool VerifyPassword(SecureString input, string hashed)
    {
        // Password in Hashed format
        var parts = hashed.Split('$');
        if (parts.Length != 4)
            return false;

        int iterations = int.Parse(parts[1]);
        byte[] salt = Convert.FromBase64String(parts[2]);
        byte[] storedHash = Convert.FromBase64String(parts[3]);

        var bstr = new System.Net.NetworkCredential("", input).Password;
        byte[] inputBytes = Encoding.UTF8.GetBytes(bstr);

        using var pbkdf2 = new Rfc2898DeriveBytes(inputBytes, salt, iterations, HashAlgorithmName.SHA1);
        byte[] inputHash = pbkdf2.GetBytes(storedHash.Length);

        return inputHash.SequenceEqual(storedHash);
    }
}
