using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DefaultLogger
{
    using System;
    using System.Text.Json.Serialization;
    using Newtonsoft.Json;

    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using Newtonsoft.Json;

    namespace Application.DefaultLogger
    {
        public class LoginAttempt
        {
            public string Timestamp { get; set; }
            public string Username { get; set; }
            public string Email { get; set; }
            public string IpAddress { get; set; }
            public string Result { get; set; }
            public string Reason { get; set; }

            // Constructor to initialize a new LoginAttempt object
            public LoginAttempt(string username, string email, string ipAddress, string result, string reason = "")
            {
                Timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                Username = username;
                Email = email;
                IpAddress = ipAddress;
                Result = result;
                Reason = reason;
            }

            // Define the path for the JSON file where login attempts will be logged
            public const string filePath = "C:\\Users\\ADMIN\\OneDrive\\Desktop\\BankNestApp\\Application\\DefaultLogger\\LoginAttempts.json";

            // Log login attempts to the JSON file (Async)
            public static async Task LogAttemptsAsync(string username, string ipAddress, string email, string result, string reason)
            {
                try
                {
                    var loginAttempt = new LoginAttempt(username, email, ipAddress, result, reason);

                     
                    if (!File.Exists(filePath))
                    {
                        await File.WriteAllTextAsync(filePath, "[]");  
                    }

                 
                    string data = await File.ReadAllTextAsync(filePath);

                  
                    List<LoginAttempt> loginAttempts = JsonConvert.DeserializeObject<List<LoginAttempt>>(data) ?? new List<LoginAttempt>();

                     
                    loginAttempts.Add(loginAttempt);

                     
                    string jsonData = JsonConvert.SerializeObject(loginAttempts, Formatting.Indented);

                    
                    await File.WriteAllTextAsync(filePath, jsonData);
                }
                catch (Exception ex)
                {
                    
                    Console.WriteLine($"An error occurred while logging the attempt: {ex.Message}");
                }
            }

             
            public static async Task<List<LoginAttempt>> ReadLoginAttemptsAsync()
            {
                try
                {
                    
                    if (!File.Exists(filePath))
                    {
                        return new List<LoginAttempt>();  
                    }

                  
                    string data = await File.ReadAllTextAsync(filePath);

                    
                    return JsonConvert.DeserializeObject<List<LoginAttempt>>(data) ?? new List<LoginAttempt>();
                }
                catch (Exception ex)
                {
                   
                    Console.WriteLine($"An error occurred while reading login attempts: {ex.Message}");
                    return new List<LoginAttempt>();  
                }
            }
        }
    }


}
