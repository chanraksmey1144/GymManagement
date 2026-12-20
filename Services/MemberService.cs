using GymManagement.Models;
using GymManagement.Repositories;

namespace GymManagement.Services
{
    public class MemberService
    {
        private readonly MemberRepository repository =
            new MemberRepository();

        public bool AddMember(Member member)
        {
            return repository.Insert(member);
        }
    }
}