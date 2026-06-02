using System;

namespace SmartCertificateVerificationSystem
{
    public class Employer : User
    {
        public void VerifyCertificate()
        {
            Console.WriteLine("Certificate Verified Successfully");
        }
    }
}