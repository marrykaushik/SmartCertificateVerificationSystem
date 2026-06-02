using System;

namespace SmartCertificateVerificationSystem
{
    public class Admin : User
    {
        public void AddStudent()
        {
            Console.WriteLine("Student Added");
        }

        public void UpdateStudent()
        {
            Console.WriteLine("Student Updated");
        }

        public void DeleteStudent()
        {
            Console.WriteLine("Student Deleted");
        }

        public void ViewAllStudents()
        {
            Console.WriteLine("Displaying All Students");
        }
    }
}