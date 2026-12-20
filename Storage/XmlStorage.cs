using GymManagement.Models;
using GymManagement.Membership;
using System.Xml.Serialization;

namespace GymManagement.Storage
{
    public class XmlStorage
    {
        private readonly string filePath;

        // CONSTRUCTOR
        public XmlStorage()
        {
            string folder = Path.GetFullPath(
                Path.Combine(
                    AppContext.BaseDirectory,
                    "..",
                    "..",
                    "..",
                    "Data",
                    "Xml"
                )
            );

            Directory.CreateDirectory(folder);

            filePath = Path.Combine(folder, "members.xml");

            if (!File.Exists(filePath))
            {
                SaveAll(new List<Member>());
            }
        }

        // SAVE ALL MEMBERS TO XML
        public void SaveAll(List<Member> members)
        {
            List<MemberXmlData> data = members.Select(member =>
                new MemberXmlData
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

            MembersXmlDocument document = new MembersXmlDocument
            {
                Members = data
            };

            XmlSerializer serializer =
                new XmlSerializer(typeof(MembersXmlDocument));

            using FileStream stream = new FileStream(
                filePath,
                FileMode.Create,
                FileAccess.Write
            );

            serializer.Serialize(stream, document);

            Console.WriteLine("XML data saved successfully!");
        }

        // LOAD ALL MEMBERS FROM XML
        public List<Member> LoadAll()
        {
            List<Member> members = new List<Member>();

            if (!File.Exists(filePath))
            {
                return members;
            }

            if (new FileInfo(filePath).Length == 0)
            {
                return members;
            }

            XmlSerializer serializer =
                new XmlSerializer(typeof(MembersXmlDocument));

            using FileStream stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read
            );

            MembersXmlDocument? document =
                serializer.Deserialize(stream) as MembersXmlDocument;

            if (document?.Members == null)
            {
                return members;
            }

            foreach (MemberXmlData item in document.Members)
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

        // DISPLAY ALL MEMBERS
        public void DisplayAll()
        {
            List<Member> members = LoadAll();

            if (members.Count == 0)
            {
                Console.WriteLine("No members found in XML File!");
                return;
            }

            Console.WriteLine("\n========== XML STORAGE DATA ==========");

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

    // XML ROOT MODEL
    [XmlRoot("Members")]
    public class MembersXmlDocument
    {
        [XmlElement("Member")]
        public List<MemberXmlData> Members { get; set; } = new();
    }

    // XML MEMBER DATA MODEL
    public class MemberXmlData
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