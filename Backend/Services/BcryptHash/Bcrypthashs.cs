using Microsoft.AspNetCore.Mvc;

namespace Backend.Services.BcryptHash;

using System.Security.Cryptography;
using System.Text;


// public static string ComputeSha256Hash(string password)
// {
//     using (SHA256 sha256 = SHA256.Create())
//     {
//         byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
//         var builder = new StringBuilder();
//
//         foreach (var b in bytes)
//         {
//             builder.Append(b.ToString("x2")); // Convert to hexadecimal
//         }
//
//         return builder.ToString();
//     }
// }
