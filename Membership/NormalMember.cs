using GymManagement.Models;

namespace GymManagement.Membership
{
    public class NormalMember : Member
    {
        // Default Constructor
        public NormalMember()
        {
        }

        // Parameterized Constructor
        public NormalMember(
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
            return "Normal Member";
        }

        // Override Annual Fee
        public override decimal CalculateAnnualFee()
        {
            return 120.00m;
        }
    }
}