using GymManagement.Models;
using GymManagement.Membership;
using System.Globalization;

namespace GymManagement.Storage
{
    public class TextStorage
    {
        private readonly string filePath;

        // CONSTRUCTOR
        public TextStorage()
        {
            string folder = Path.GetFullPath(
                Path.Combine(
                    AppContext.BaseDirectory,
                    "..",
                    "..",
                    "..",
                    "Data",
                    "Text"
                )
            );

            Directory.CreateDirectory(folder);

            filePath = Path.Combine(folder, "members.txt");

            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, string.Empty);
            }
        }

        // SAVE ALL MEMBERS
        public void SaveAll(List<Member> members)
        {
            using StreamWriter writer = new StreamWriter(filePath, false);

            foreach (Member member in members)
            {
                string[] data =
                {
                    member.MemberId.ToString(),
                    Uri.EscapeDataString(member.MemberCode),
                    Uri.EscapeDataString(member.FirstName),
                    Uri.EscapeDataString(member.LastName),
                    Uri.EscapeDataString(member.Gender),
                    member.DateOfBirth.ToString("O"),
                    Uri.EscapeDataString(member.Phone),
                    Uri.EscapeDataString(member.Email),
                    Uri.EscapeDataString(member.Address),
                    member.JoinDate.ToString("O"),
                    member.IsActive.ToString(),
                    Uri.EscapeDataString(member.GetMembershipType())
                };

                writer.WriteLine(string.Join("|", data));
            }

            Console.WriteLine("Text data saved successfully!");
        }

        // LOAD ALL MEMBERS
        public List<Member> LoadAll()
        {
            List<Member> members = new List<Member>();

            if (!File.Exists(filePath))
            {
                return members;
            }

            using StreamReader reader = new StreamReader(filePath);

            string? line;

            while ((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] data = line.Split('|');

                if (data.Length != 12)
                    continue;

                int memberId = int.Parse(data[0]);

                string memberCode = Uri.UnescapeDataString(data[1]);
                string firstName = Uri.UnescapeDataString(data[2]);
                string lastName = Uri.UnescapeDataString(data[3]);
                string gender = Uri.UnescapeDataString(data[4]);

                DateTime dateOfBirth = DateTime.Parse(
                    data[5],
                    CultureInfo.InvariantCulture
                );

                string phone = Uri.UnescapeDataString(data[6]);
                string email = Uri.UnescapeDataString(data[7]);
                string address = Uri.UnescapeDataString(data[8]);

                DateTime joinDate = DateTime.Parse(
                    data[9],
                    CultureInfo.InvariantCulture
                );

                bool isActive = bool.Parse(data[10]);

                string membershipType = Uri.UnescapeDataString(data[11]);

                Member member;

                if (membershipType == "VIP Member")
                {
                    member = new VIPMember(
                        memberId,
                        memberCode,
                        firstName,
                        lastName,
                        gender,
                        dateOfBirth,
                        phone,
                        email,
                        address
                    );
                }
                else
                {
                    member = new NormalMember(
                        memberId,
                        memberCode,
                        firstName,
                        lastName,
                        gender,
                        dateOfBirth,
                        phone,
                        email,
                        address
                    );
                }

                member.JoinDate = joinDate;
                member.IsActive = isActive;

                members.Add(member);
            }

            return members;
        }

        // DISPLAY ALL MEMBERS
        public void DisplayAll()
        {
            List<Member> members = LoadAll();

            if (members.Count == 0)
            {
                Console.WriteLine("No members found in Text File!");
                return;
            }

            Console.WriteLine("\n========== TEXT STORAGE DATA ==========");

            foreach (Member member in members)
            {
                member.DisplayInfo();
            }

            Console.WriteLine($"Total Members: {members.Count}");
        }

        // GET FILE PATH
        public string GetFilePath()
        {
            return filePath;
        }
    }
}