
using GymManagement.Models;

namespace GymManagement.Collections
{
    public class GymCollection
    {
        // Store members using List
        public List<Member> Members { get; set; } = new();

        // Store members using Dictionary
        public Dictionary<int, Member> MemberDictionary { get; set; } = new();

        // ADD MEMBER
        public void AddMember(Member member)
        {
            // Check duplicate Member ID
            if (MemberDictionary.ContainsKey(member.MemberId))
            {
                Console.WriteLine("Member ID already exists!");
                return;
            }

            // Add to List
            Members.Add(member);

            // Add to Dictionary
            MemberDictionary.Add(member.MemberId, member);

            Console.WriteLine("Member added to Collection successfully!");
        }

        // DISPLAY ALL MEMBERS
        public void DisplayMembers()
        {
            if (Members.Count == 0)
            {
                Console.WriteLine("\nNo members found!");
                return;
            }

            Console.WriteLine("\n========== ALL GYM MEMBERS ==========");

            foreach (Member member in Members)
            {
                member.DisplayInfo();
            }

            Console.WriteLine($"Total Members: {Members.Count}");
        }

        // SEARCH MEMBER
        public Member? FindMember(int memberId)
        {
            MemberDictionary.TryGetValue(memberId, out Member? member);

            return member;
        }

        // UPDATE MEMBER
        public bool UpdateMember(
            int memberId,
            string firstName,
            string lastName,
            string phone,
            string email,
            string address)
        {
            Member? member = FindMember(memberId);

            if (member == null)
            {
                return false;
            }

            member.FirstName = firstName;
            member.LastName = lastName;
            member.Phone = phone;
            member.Email = email;
            member.Address = address;

            return true;
        }

        // DELETE MEMBER
        public bool DeleteMember(int memberId)
        {
            Member? member = FindMember(memberId);

            if (member == null)
            {
                return false;
            }

            Members.Remove(member);
            MemberDictionary.Remove(memberId);

            return true;
        }

        // GET TOTAL MEMBERS
        public int GetTotalMembers()
        {
            return Members.Count;
        }
    }
}