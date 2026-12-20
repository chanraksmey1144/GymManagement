using GymManagement.Models;
using GymManagement.Membership;
using System.Text.Json;

namespace GymManagement.Collections
{
    public class CollectionStorage
    {
        private readonly string folderPath;
        private readonly string listFilePath;
        private readonly string dictionaryFilePath;

        // CONSTRUCTOR
        public CollectionStorage()
        {
            folderPath = Path.GetFullPath(
                Path.Combine(
                    AppContext.BaseDirectory,
                    "..",
                    "..",
                    "..",
                    "Data",
                    "Collection"
                )
            );

            Directory.CreateDirectory(folderPath);

            listFilePath = Path.Combine(
                folderPath,
                "members_list.json"
            );

            dictionaryFilePath = Path.Combine(
                folderPath,
                "members_dictionary.json"
            );
        }

        // SAVE LIST COLLECTION
        public void SaveList(List<Member> members)
        {
            List<CollectionMemberData> data = members
                .Select(member => ConvertToData(member))
                .ToList();

            JsonSerializerOptions options = new()
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(data, options);

            File.WriteAllText(listFilePath, json);

            Console.WriteLine("List Collection saved successfully!");
        }

        // SAVE DICTIONARY COLLECTION
        public void SaveDictionary(Dictionary<int, Member> dictionary)
        {
            Dictionary<int, CollectionMemberData> data = dictionary
                .ToDictionary(
                    item => item.Key,
                    item => ConvertToData(item.Value)
                );

            JsonSerializerOptions options = new()
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(data, options);

            File.WriteAllText(dictionaryFilePath, json);

            Console.WriteLine("Dictionary Collection saved successfully!");
        }

        // SAVE BOTH COLLECTIONS
        public void SaveAll(GymCollection gym)
        {
            SaveList(gym.Members);

            SaveDictionary(gym.MemberDictionary);
        }

        // LOAD LIST COLLECTION
        public List<Member> LoadList()
        {
            if (!File.Exists(listFilePath))
                return new List<Member>();

            string json = File.ReadAllText(listFilePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<Member>();

            List<CollectionMemberData> data =
                JsonSerializer.Deserialize<List<CollectionMemberData>>(json)
                ?? new List<CollectionMemberData>();

            return data.Select(ConvertToMember).ToList();
        }

        // LOAD DICTIONARY COLLECTION
        public Dictionary<int, Member> LoadDictionary()
        {
            if (!File.Exists(dictionaryFilePath))
                return new Dictionary<int, Member>();

            string json = File.ReadAllText(dictionaryFilePath);

            if (string.IsNullOrWhiteSpace(json))
                return new Dictionary<int, Member>();

            Dictionary<int, CollectionMemberData> data =
                JsonSerializer.Deserialize<Dictionary<int, CollectionMemberData>>(json)
                ?? new Dictionary<int, CollectionMemberData>();

            return data.ToDictionary(
                item => item.Key,
                item => ConvertToMember(item.Value)
            );
        }

        // DISPLAY LIST COLLECTION
        public void DisplayList()
        {
            List<Member> members = LoadList();

            Console.WriteLine("\n========== LIST COLLECTION ==========");

            if (members.Count == 0)
            {
                Console.WriteLine("No members found!");
                return;
            }

            foreach (Member member in members)
            {
                member.DisplayInfo();
            }

            Console.WriteLine($"Total List Members: {members.Count}");
        }

        // DISPLAY DICTIONARY COLLECTION
        public void DisplayDictionary()
        {
            Dictionary<int, Member> dictionary = LoadDictionary();

            Console.WriteLine("\n========== DICTIONARY COLLECTION ==========");

            if (dictionary.Count == 0)
            {
                Console.WriteLine("No members found!");
                return;
            }

            foreach (KeyValuePair<int, Member> item in dictionary)
            {
                Console.WriteLine($"Dictionary Key: {item.Key}");

                item.Value.DisplayInfo();
            }

            Console.WriteLine($"Total Dictionary Members: {dictionary.Count}");
        }

        // GET LIST FILE PATH
        public string GetListFilePath()
        {
            return listFilePath;
        }

        // GET DICTIONARY FILE PATH
        public string GetDictionaryFilePath()
        {
            return dictionaryFilePath;
        }

        // CONVERT MEMBER TO DATA
        private CollectionMemberData ConvertToData(Member member)
        {
            return new CollectionMemberData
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
            };
        }

        // CONVERT DATA TO MEMBER
        private Member ConvertToMember(CollectionMemberData data)
        {
            Member member;

            if (data.MembershipType == "VIP Member")
            {
                member = new VIPMember(
                    data.MemberId,
                    data.MemberCode,
                    data.FirstName,
                    data.LastName,
                    data.Gender,
                    data.DateOfBirth,
                    data.Phone,
                    data.Email,
                    data.Address
                );
            }
            else
            {
                member = new NormalMember(
                    data.MemberId,
                    data.MemberCode,
                    data.FirstName,
                    data.LastName,
                    data.Gender,
                    data.DateOfBirth,
                    data.Phone,
                    data.Email,
                    data.Address
                );
            }

            member.JoinDate = data.JoinDate;
            member.IsActive = data.IsActive;

            return member;
        }
    }

    // COLLECTION DATA MODEL
    public class CollectionMemberData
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