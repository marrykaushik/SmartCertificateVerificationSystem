using System;

namespace SmartCertificateVerificationSystem
{
    public class Certificate
    {
        public string CertificateID { get; set; }
        public string StudentName { get; set; }
        public string AwardTitle { get; set; }
        public DateTime CompletionDate { get; set; }
        public bool IsValid { get; set; }

        public void DisplayCertificate()
        {
            Console.WriteLine("Certificate ID: " + CertificateID);
            Console.WriteLine("Student Name: " + StudentName);
            Console.WriteLine("Award Title: " + AwardTitle);
            Console.WriteLine("Completion Date: " + CompletionDate.ToShortDateString());
        }
    }
}