using System;

namespace SmartCertificateVerificationSystem
{
    public class Student : User
    {
        public string StudentID { get; set; }
        public double GPA { get; set; }

        public void ViewTranscript()
        {
            Console.WriteLine("Transcript Displayed");
        }
    }
}