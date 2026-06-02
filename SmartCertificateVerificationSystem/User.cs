using System;

namespace SmartCertificateVerificationSystem
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }

        public void Login()
        {
            Console.WriteLine("Login Successful");
        }

        public void Logout()
        {
            Console.WriteLine("Logout Successful");
        }
    }
}