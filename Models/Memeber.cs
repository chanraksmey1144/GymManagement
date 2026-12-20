using System;

namespace GymManagement.Models
{
    public class Member
    {
        // Member Information
        public int MemberId { get; set; }

        public string MemberCode { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Gender { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public string Phone { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public DateTime JoinDate { get; set; }

        public bool IsActive { get; set; }

        // Default Constructor
        public Member()
        {
            JoinDate = DateTime.Now;
            IsActive = true;
        }

        // Parameterized Constructor
        public Member(
            int memberId,
            string memberCode,
            string firstName,
            string lastName,
            string gender,
            DateTime dateOfBirth,
            string phone,
            string email,
            string address)
        {
            MemberId = memberId;
            MemberCode = memberCode;
            FirstName = firstName;
            LastName = lastName;
            Gender = gender;
            DateOfBirth = dateOfBirth;
            Phone = phone;
            Email = email;
            Address = address;

            JoinDate = DateTime.Now;
            IsActive = true;
        }

        // Virtual Method
        public virtual string GetMembershipType()
        {
            return "General Member";
        }

        // Virtual Method
        public virtual decimal CalculateAnnualFee()
        {
            return 120.00m;
        }

        // Display Member Information
        public virtual void DisplayInfo()
        {
            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Member ID: {MemberId}");
            Console.WriteLine($"Member Code: {MemberCode}");
            Console.WriteLine($"Name: {FirstName} {LastName}");
            Console.WriteLine($"Gender: {Gender}");
            Console.WriteLine($"Date of Birth: {DateOfBirth:yyyy-MM-dd}");
            Console.WriteLine($"Phone: {Phone}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine($"Join Date: {JoinDate:yyyy-MM-dd}");
            Console.WriteLine($"Membership: {GetMembershipType()}");
            Console.WriteLine($"Annual Fee: ${CalculateAnnualFee():F2}");
            Console.WriteLine($"Status: {(IsActive ? "Active" : "Inactive")}");
            Console.WriteLine("----------------------------------");
        }
    }
}