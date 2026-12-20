using GymManagement.Models;
using GymManagement.Membership;
using System.Text;


namespace GymManagement.Storage
{
    public class BinaryStorage
    {
        private readonly string filePath;

        public BinaryStorage()
        {
            string folder = Path.GetFullPath(
                Path.Combine(
                    AppContext.BaseDirectory,
                    "..",
                    "..",
                    "..",
                    "Data",
                    "Binary"
                )
            );

            Directory.CreateDirectory(folder);

            filePath = Path.Combine(folder, "members.dat");
        }

        // SAVE ALL MEMBERS
        // SAVE ALL MEMBERS TO BINARY FILE
        public void SaveAll(List<Member> members)
        {

            // Display the file path being used
            //Console.WriteLine("SAVING FILE: " + filePath);

            using FileStream stream = new FileStream(
                filePath,
                FileMode.Create,
                FileAccess.Write
            );

            using BinaryWriter writer = new BinaryWriter(
                stream,
                Encoding.UTF8
            );

            writer.Write(members.Count);

            foreach (Member member in members)
            {
                writer.Write(member.MemberId);
                writer.Write(member.MemberCode);
                writer.Write(member.FirstName);
                writer.Write(member.LastName);
                writer.Write(member.Gender);
                writer.Write(member.DateOfBirth.ToBinary());
                writer.Write(member.Phone);
                writer.Write(member.Email);
                writer.Write(member.Address);
                writer.Write(member.JoinDate.ToBinary());
                writer.Write(member.IsActive);
                writer.Write(member.GetMembershipType());
            }

            Console.WriteLine("Binary data saved successfully!");
        }

        // LOAD ALL MEMBERS
        // LOAD ALL MEMBERS FROM BINARY FILE
        public List<Member> LoadAll()
        {

            // Display the file path being loaded
            //Console.WriteLine("LOADING FILE: " + filePath);

            List<Member> members = new List<Member>();

            // Check whether the file exists
            if (!File.Exists(filePath))
            {
                return members;
            }

            // Check whether the file is empty
            if (new FileInfo(filePath).Length < sizeof(int))
            {
                return members;
            }

            using FileStream stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read
            );

            using BinaryReader reader = new BinaryReader(
                stream,
                Encoding.UTF8
            );

            // Read total number of members
            int count = reader.ReadInt32();

            // Validate member count
            if (count < 0 || count > 100000)
            {
                throw new InvalidDataException(
                    "Invalid member count in binary file."
                );
            }

            // Read each member
            for (int i = 0; i < count; i++)
            {
                int memberId = reader.ReadInt32();

                string memberCode = reader.ReadString();

                string firstName = reader.ReadString();

                string lastName = reader.ReadString();

                string gender = reader.ReadString();

                DateTime dateOfBirth =
                    DateTime.FromBinary(reader.ReadInt64());

                string phone = reader.ReadString();

                string email = reader.ReadString();

                string address = reader.ReadString();

                DateTime joinDate =
                    DateTime.FromBinary(reader.ReadInt64());

                bool isActive = reader.ReadBoolean();

                string membershipType = reader.ReadString();

                Member member;

                // Recreate VIP Member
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
                // Recreate Normal Member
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

                // Restore additional information
                member.JoinDate = joinDate;
                member.IsActive = isActive;

                members.Add(member);
            }

            return members;
        }

        // GET FILE PATH
        public string GetFilePath()
        {
            return filePath;
        }

        // SAVE READABLE MEMBER INFORMATION
        public void SaveReadableFile(List<Member> members)
        {
            string readablePath = Path.Combine(
                Path.GetDirectoryName(filePath)!,
                "members_readable.txt"
            );

            using StreamWriter writer = new StreamWriter(readablePath, false);

            writer.WriteLine("========== GYM MANAGEMENT MEMBERS ==========");
            writer.WriteLine();

            foreach (Member member in members)
            {
                writer.WriteLine($"Member ID: {member.MemberId}");
                writer.WriteLine($"Member Code: {member.MemberCode}");
                writer.WriteLine($"Name: {member.FirstName} {member.LastName}");
                writer.WriteLine($"Gender: {member.Gender}");
                writer.WriteLine($"Date of Birth: {member.DateOfBirth:yyyy-MM-dd}");
                writer.WriteLine($"Phone: {member.Phone}");
                writer.WriteLine($"Email: {member.Email}");
                writer.WriteLine($"Address: {member.Address}");
                writer.WriteLine($"Join Date: {member.JoinDate:yyyy-MM-dd}");
                writer.WriteLine($"Membership: {member.GetMembershipType()}");
                writer.WriteLine($"Annual Fee: ${member.CalculateAnnualFee():F2}");
                writer.WriteLine($"Status: {(member.IsActive ? "Active" : "Inactive")}");

                writer.WriteLine("--------------------------------------------");
            }

            writer.WriteLine($"Total Members: {members.Count}");
        }


        // DISPLAY ALL MEMBERS FROM BINARY FILE
        public void DisplayAll()
        {
            List<Member> members = LoadAll();

            if (members.Count == 0)
            {
                Console.WriteLine("No members found in Binary File!");
                return;
            }

            Console.WriteLine("\n========== BINARY FILE DATA ==========");

            foreach (Member member in members)
            {
                member.DisplayInfo();
            }

            Console.WriteLine($"Total Members: {members.Count}");
        }

    }
}