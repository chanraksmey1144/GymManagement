using System;
using System.Collections.Generic;
using System.Linq;
using GymManagement.Models;

namespace GymManagement.Queries
{
    public class MemberQueries
    {
        // 1. SEARCH MEMBER BY ID
        public Member? SearchById(
            List<Member> members, int memberId)
        {
            return members.FirstOrDefault(
                m => m.MemberId == memberId);
        }

        // 2. SEARCH MEMBER BY NAME
        public List<Member> SearchByName(
            List<Member> members, string name)
        {
            return members
                .Where(m =>
                    m.FirstName.Contains(
                        name,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    m.LastName.Contains(
                        name,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // 3. SHOW VIP MEMBERS
        public List<Member> GetVIPMembers(
            List<Member> members)
        {
            return members
                .Where(m =>
                    m.GetMembershipType() == "VIP Member")
                .ToList();
        }

        // 4. SHOW NORMAL MEMBERS
        public List<Member> GetNormalMembers(
            List<Member> members)
        {
            return members
                .Where(m =>
                    m.GetMembershipType() == "Normal Member")
                .ToList();
        }

        // 5. SHOW ALL MEMBERS
        public List<Member> GetAllMembers(
            List<Member> members)
        {
            return members.ToList();
        }
    }
}