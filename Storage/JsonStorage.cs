using GymManagement.Models;
using GymManagement.Membership;
using System.Text.Json;

namespace GymManagement.Storage
{
    public class JsonStorage
    {
        private readonly string filePath;

        public JsonStorage()
        {
            string folder = Path.GetFullPath(
                Path.Combine(
                    AppContext.BaseDirectory,
                    "..",
                    "..",
                    "..",
                    "Data",
                    "Json"
                )
            );

            Directory.CreateDirectory(folder);

            filePath = Path.Combine(folder, "members.json");

            // Create JSON file if it does not exist
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "[]");
            }
        }

        // SAVE ALL MEMBERS TO JSON
        public void SaveAll(List<Member> members)
        {
            List<MemberJsonData> data = members.Select(member =>
                new MemberJsonData
                {
                    MemberId = member.MemberId,
                    MemberCode = member.MemberCode,
                    FirstName = member.FirstName,
                    LastName = member.LastName,
                    Gender = member.Gender,
                    DateOfBirth = member.DateOfBirth,
                    Phone = member.Phone,
                    Email = member.Email,
                    Address = member.Address,
                    JoinDate = member.JoinDate,
                    IsActive = member.IsActive,
                    MembershipType = member.GetMembershipType(),
                    AnnualFee = member.CalculateAnnualFee()
                }).ToList();

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(data, options);

            File.WriteAllText(filePath, json);

            Console.WriteLine("JSON data saved successfully!");
        }

        // LOAD ALL MEMBERS FROM JSON
        public List<Member> LoadAll()
        {
            if (!File.Exists(filePath))
            {
                return new List<Member>();
            }

            string json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Member>();
            }

            List<MemberJsonData> data =
                JsonSerializer.Deserialize<List<MemberJsonData>>(json)
                ?? new List<MemberJsonData>();

            List<Member> members = new List<Member>();

            foreach (MemberJsonData item in data)
            {
                Member member;

                if (item.MembershipType == "VIP Member")
                {
                    member = new VIPMember(
                        item.MemberId,
                        item.MemberCode,
                        item.FirstName,
                        item.LastName,
                        item.Gender,
                        item.DateOfBirth,
                        item.Phone,
                        item.Email,
                        item.Address
                    );
                }
                else
                {
                    member = new NormalMember(
                        item.MemberId,
                        item.MemberCode,
                        item.FirstName,
                        item.LastName,
                        item.Gender,
                        item.DateOfBirth,
                        item.Phone,
                        item.Email,
                        item.Address
                    );
                }

                member.JoinDate = item.JoinDate;
                member.IsActive = item.IsActive;

                members.Add(member);
            }

            return members;
        }

        // DISPLAY JSON DATA
        public void DisplayAll()
        {
            List<Member> members = LoadAll();

            if (members.Count == 0)
            {
                Console.WriteLine("No members found in JSON file!");
                return;
            }

            Console.WriteLine("\n========== JSON STORAGE DATA ==========");

            foreach (Member member in members)
            {
                member.DisplayInfo();
            }

            Console.WriteLine($"Total Members: {members.Count}");
        }

        // GET JSON FILE PATH
        public string GetFilePath()
        {
            return filePath;
        }
    }

    // JSON DATA MODEL
    public class MemberJsonData
    {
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
        public string MembershipType { get; set; } = string.Empty;
        public decimal AnnualFee { get; set; }
    }
}