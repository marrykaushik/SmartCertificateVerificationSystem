using System;

namespace SmartCertificateVerificationSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== Smart Certificate Verification System =====");

            Certificate cert = new Certificate
            {
                CertificateID = "CERT001",
                StudentName = "Vishal",
                AwardTitle = "Diploma in IT",
                CompletionDate = DateTime.Now,
                IsValid = true
            };

            cert.DisplayCertificate();

            Console.WriteLine("Certificate Status: Valid");

            Console.ReadKey();
        }
    }
}