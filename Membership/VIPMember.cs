using GymManagement.Models;

namespace GymManagement.Membership
{
    public class VIPMember : Member
    {
        // Default Constructor
        public VIPMember()
        {
        }

        // Parameterized Constructor
        public VIPMember(
            int memberId,
            string memberCode,
            string firstName,
            string lastName,
            string gender,
            DateTime dateOfBirth,
            string phone,
            string email,
            string address)
            : base(
                memberId,
                memberCode,
                firstName,
                lastName,
                gender,
                dateOfBirth,
                phone,
                email,
                address)
        {
        }

        // Override Membership Type
        public override string GetMembershipType()
        {
            return "VIP Member";
        }

        // Override Annual Fee
        public override decimal CalculateAnnualFee()
        {
            return 250.00m;
        }
    }
}