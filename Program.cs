using GymManagement.Storage;
using GymManagement.Models;
using GymManagement.Membership;
using GymManagement.Collections;
using System.Globalization;
using GymManagement.Database;
using GymManagement.Services;
using GymManagement.Queries;

namespace GymManagement
{
    internal class Program
    {
        // COLLECTION
        static GymCollection gym = new GymCollection();

        // STORAGE OBJECTS
        static BinaryStorage binaryStorage = new BinaryStorage();
        static JsonStorage jsonStorage = new JsonStorage();
        static TextStorage textStorage = new TextStorage();
        static XmlStorage xmlStorage = new XmlStorage();
        static CollectionStorage collectionStorage = new CollectionStorage();
        static MemberService memberService = new MemberService();
        // DATABASE CONNECTION
        static DatabaseConnection databaseConnection = new DatabaseConnection();
        static TelegramService telegramService = new TelegramService();
        static MemberQueries memberQueries = new MemberQueries();
        // MAIN METHOD
        static void Main(string[] args)
        {
            LoadMembersAtStartup();

            //static async Task Main(string[] args)
            //{
            //    DatabaseConnection db = new DatabaseConnection();

            //    await db.TestConnectionAsync();

            //    Console.ReadKey();
            //}

            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.WriteLine("======================================");
                Console.WriteLine("        GYM MANAGEMENT SYSTEM");
                Console.WriteLine("======================================");
                Console.WriteLine("1. Add Member");
                Console.WriteLine("2. Display All Members");
                Console.WriteLine("3. Search Member");
                Console.WriteLine("4. Update Member");
                Console.WriteLine("5. Delete Member");
                Console.WriteLine("6. Display Total Members");
                Console.WriteLine("--------------------------------------");
                Console.WriteLine("7. Display Binary File Data");
                Console.WriteLine("8. Save All Members to Binary");
                Console.WriteLine("9. Display JSON File Data");
                Console.WriteLine("10. Save All Members to JSON");
                Console.WriteLine("11. Display Text File Data");
                Console.WriteLine("12. Display XML File Data");
                Console.WriteLine("--------------------------------------");
                Console.WriteLine("13. Display List Collection");
                Console.WriteLine("14. Display Dictionary Collection");
                Console.WriteLine("15. Save All Collections");
                Console.WriteLine("16. LINQ Operations");
                Console.WriteLine("0. Exit");
                Console.WriteLine("======================================");

                Console.Write("Enter your choice: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddMember();
                        break;

                    case "2":
                        DisplayMembers();
                        break;

                    case "3":
                        SearchMember();
                        break;

                    case "4":
                        UpdateMember();
                        break;

                    case "5":
                        DeleteMember();
                        break;

                    case "6":
                        DisplayTotalMembers();
                        break;

                    case "7":
                        DisplayBinaryData();
                        break;

                    case "8":
                        SaveBinaryData();
                        break;

                    case "9":
                        DisplayJsonData();
                        break;

                    case "10":
                        SaveJsonData();
                        break;

                    case "11":
                        DisplayTextData();
                        break;

                    case "12":
                        DisplayXmlData();
                        break;

                    case "13":
                        DisplayListCollection();
                        break;

                    case "14":
                        DisplayDictionaryCollection();
                        break;

                    case "15":
                        SaveCollectionData();
                        break;

                    case "16":
                        LINQMenu();
                        break;

                    case "0":
                        SaveAllStorage();

                        running = false;

                        Console.WriteLine(
                            "\nThank you for using Gym Management System!"
                        );
                        break;

                    default:
                        Console.WriteLine("\nInvalid choice!");
                        Pause();
                        break;
                }
            }
        }

        // LOAD MEMBERS WHEN APPLICATION STARTS
        //static void LoadMembersAtStartup()
        //{
        //    Console.WriteLine("Loading Gym Management System...");

        //    try
        //    {
        //        Console.WriteLine("Connecting to MySQL Database...");

        //        bool connected = databaseConnection.TestConnection();

        //        if (connected)
        //        {
        //            Console.WriteLine("MySQL connected successfully!");
        //        }
        //        else
        //        {
        //            Console.WriteLine("MySQL connection failed!");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Database error!");
        //        Console.WriteLine(ex.Message);
        //    }

        //    Pause();
        //}
        static void LoadMembersAtStartup()
        {
            Console.WriteLine("Loading Gym Management System...");

            try
            {
                Console.WriteLine("Connecting to MySQL Database...");

                bool connected = databaseConnection.TestConnection();

                if (connected)
                {
                    Console.WriteLine("MySQL connected successfully!");
                }
                else
                {
                    Console.WriteLine("MySQL connection failed!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Database error!");
                Console.WriteLine(ex.Message);
            }

            Pause();
        }

        // SAVE ALL STORAGE
        static void SaveAllStorage()
        {
            binaryStorage.SaveAll(gym.Members);
            binaryStorage.SaveReadableFile(gym.Members);

            jsonStorage.SaveAll(gym.Members);

            textStorage.SaveAll(gym.Members);

            xmlStorage.SaveAll(gym.Members);

            collectionStorage.SaveAll(gym);
        }

        // ADD MEMBER
        static void AddMember()
        {
            Console.Clear();

            Console.WriteLine("========== ADD NEW MEMBER ==========");
            Console.WriteLine("1. Normal Member");
            Console.WriteLine("2. VIP Member");

            Console.Write("Choose Membership Type: ");
            string? choice = Console.ReadLine();

            if (choice != "1" && choice != "2")
            {
                Console.WriteLine("Invalid membership type!");
                Pause();
                return;
            }

            int memberId = ReadInteger("Enter Member ID: ");

            // CHECK DUPLICATE ID BEFORE ADDING
            if (gym.FindMember(memberId) != null)
            {
                Console.WriteLine("Member ID already exists!");
                Pause();
                return;
            }

            string memberCode = ReadRequired("Enter Member Code: ");
            string firstName = ReadRequired("Enter First Name: ");
            string lastName = ReadRequired("Enter Last Name: ");
            string gender = ReadRequired("Enter Gender: ");

            DateTime dateOfBirth =
                ReadDate("Enter Date of Birth (yyyy-MM-dd): ");

            string phone = ReadRequired("Enter Phone: ");
            string email = ReadRequired("Enter Email: ");
            string address = ReadRequired("Enter Address: ");

            Member member;

            // CREATE NORMAL MEMBER
            if (choice == "1")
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
            // CREATE VIP MEMBER
            else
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

            // ADD MEMBER TO LIST AND DICTIONARY
            gym.AddMember(member);

            Console.WriteLine("Member added to Collection successfully!");

            // Save member to MySQL Database
            bool savedToDatabase = memberService.AddMember(member);

            if (savedToDatabase)
            {
                Console.WriteLine("Member saved to MySQL successfully!");
            }
            else
            {
                Console.WriteLine("Failed to save member to MySQL!");
            }

            // Send member information to Telegram
            bool sent = telegramService.SendMemberNotification(member);

            if (sent)
            {
                Console.WriteLine("Member information sent to Telegram!");
            }
            else
            {
                Console.WriteLine("Failed to send member information to Telegram!");
            }

            // Save to other storage systems
            SaveAllStorage();

            member.DisplayInfo();

            Pause();
        }

        // DISPLAY ALL MEMBERS
        static void DisplayMembers()
        {
            Console.Clear();

            Console.WriteLine("========== ALL GYM MEMBERS ==========");

            gym.DisplayMembers();

            Pause();
        }

        // SEARCH MEMBER
        static void SearchMember()
        {
            Console.Clear();

            Console.WriteLine("========== SEARCH MEMBER ==========");

            int memberId =
                ReadInteger("Enter Member ID to search: ");

            Member? member = gym.FindMember(memberId);

            if (member != null)
            {
                Console.WriteLine("\nMember found!");
                member.DisplayInfo();
            }
            else
            {
                Console.WriteLine("\nMember not found!");
            }

            Pause();
        }

        // UPDATE MEMBER
        static void UpdateMember()
        {
            Console.Clear();

            Console.WriteLine("========== UPDATE MEMBER ==========");

            int memberId =
                ReadInteger("Enter Member ID to update: ");

            Member? member = gym.FindMember(memberId);

            if (member == null)
            {
                Console.WriteLine("\nMember not found!");
                Pause();
                return;
            }

            Console.WriteLine("\nCurrent Member Information:");

            member.DisplayInfo();

            Console.WriteLine("\nEnter New Information:");

            string firstName =
                ReadRequired("Enter New First Name: ");

            string lastName =
                ReadRequired("Enter New Last Name: ");

            string phone =
                ReadRequired("Enter New Phone: ");

            string email =
                ReadRequired("Enter New Email: ");

            string address =
                ReadRequired("Enter New Address: ");

            bool updated = gym.UpdateMember(
                memberId,
                firstName,
                lastName,
                phone,
                email,
                address
            );

            if (updated)
            {
                SaveAllStorage();

                Console.WriteLine("\nMember updated successfully!");

                member.DisplayInfo();
            }
            else
            {
                Console.WriteLine("\nMember update failed!");
            }

            Pause();
        }

        // DELETE MEMBER
        static void DeleteMember()
        {
            Console.Clear();

            Console.WriteLine("========== DELETE MEMBER ==========");

            int memberId =
                ReadInteger("Enter Member ID to delete: ");

            Member? member = gym.FindMember(memberId);

            if (member == null)
            {
                Console.WriteLine("\nMember not found!");
                Pause();
                return;
            }

            Console.WriteLine("\nMember Information:");

            member.DisplayInfo();

            Console.Write(
                "\nAre you sure you want to delete this member? (Y/N): "
            );

            string? confirmation = Console.ReadLine();

            if (confirmation?.ToUpper() == "Y")
            {
                bool deleted = gym.DeleteMember(memberId);

                if (deleted)
                {
                    SaveAllStorage();

                    Console.WriteLine(
                        "\nMember deleted successfully!"
                    );
                }
                else
                {
                    Console.WriteLine("\nDelete operation failed!");
                }
            }
            else
            {
                Console.WriteLine("\nDelete operation cancelled.");
            }

            Pause();
        }

        // DISPLAY TOTAL MEMBERS
        static void DisplayTotalMembers()
        {
            Console.Clear();

            Console.WriteLine("========== MEMBER STATISTICS ==========");

            Console.WriteLine(
                $"Total Members: {gym.GetTotalMembers()}"
            );

            Pause();
        }

        // READ INTEGER
        static int ReadInteger(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out int value)
                    && value > 0)
                {
                    return value;
                }

                Console.WriteLine(
                    "Please enter a valid positive number."
                );
            }
        }

        // READ REQUIRED STRING
        static string ReadRequired(string message)
        {
            while (true)
            {
                Console.Write(message);

                string? value = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value.Trim();
                }

                Console.WriteLine(
                    "This field cannot be empty."
                );
            }
        }

        // READ DATE
        static DateTime ReadDate(string message)
        {
            while (true)
            {
                Console.Write(message);

                string? input = Console.ReadLine();

                if (DateTime.TryParseExact(
                    input,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date))
                {
                    if (date.Date <= DateTime.Today)
                    {
                        return date;
                    }
                }

                Console.WriteLine(
                    "Invalid date. Use yyyy-MM-dd and enter a date that is not in the future."
                );
            }
        }

        // DISPLAY BINARY FILE DATA
        static void DisplayBinaryData()
        {
            Console.Clear();

            Console.WriteLine(
                "========== BINARY STORAGE VIEWER =========="
            );

            binaryStorage.DisplayAll();

            Console.WriteLine("\nBinary File Location:");

            Console.WriteLine(binaryStorage.GetFilePath());

            Pause();
        }

        // SAVE BINARY DATA
        static void SaveBinaryData()
        {
            Console.Clear();

            Console.WriteLine("========== SAVE BINARY DATA ==========");

            binaryStorage.SaveAll(gym.Members);

            binaryStorage.SaveReadableFile(gym.Members);

            Console.WriteLine("\nAll members saved successfully!");

            Console.WriteLine("\nBinary File Location:");

            Console.WriteLine(binaryStorage.GetFilePath());

            Pause();
        }

        // DISPLAY JSON DATA
        static void DisplayJsonData()
        {
            Console.Clear();

            Console.WriteLine(
                "========== JSON STORAGE VIEWER =========="
            );

            jsonStorage.DisplayAll();

            Console.WriteLine("\nJSON File Location:");

            Console.WriteLine(jsonStorage.GetFilePath());

            Pause();
        }

        // SAVE JSON DATA
        static void SaveJsonData()
        {
            Console.Clear();

            Console.WriteLine("========== SAVE JSON DATA ==========");

            jsonStorage.SaveAll(gym.Members);

            Console.WriteLine("\nAll members saved successfully!");

            Console.WriteLine("\nJSON File Location:");

            Console.WriteLine(jsonStorage.GetFilePath());

            Pause();
        }

        // DISPLAY TEXT DATA
        static void DisplayTextData()
        {
            Console.Clear();

            Console.WriteLine(
                "========== TEXT STORAGE VIEWER =========="
            );

            textStorage.DisplayAll();

            Console.WriteLine("\nText File Location:");

            Console.WriteLine(textStorage.GetFilePath());

            Pause();
        }

        // DISPLAY XML DATA
        static void DisplayXmlData()
        {
            Console.Clear();

            Console.WriteLine(
                "========== XML STORAGE VIEWER =========="
            );

            xmlStorage.DisplayAll();

            Console.WriteLine("\nXML File Location:");

            Console.WriteLine(xmlStorage.GetFilePath());

            Pause();
        }

        // DISPLAY LIST COLLECTION
        static void DisplayListCollection()
        {
            Console.Clear();

            Console.WriteLine(
                "========== LIST COLLECTION VIEWER =========="
            );

            collectionStorage.DisplayList();

            Console.WriteLine("\nList File Location:");

            Console.WriteLine(
                collectionStorage.GetListFilePath()
            );

            Pause();
        }

        // DISPLAY DICTIONARY COLLECTION
        static void DisplayDictionaryCollection()
        {
            Console.Clear();

            Console.WriteLine(
                "========== DICTIONARY COLLECTION VIEWER =========="
            );

            collectionStorage.DisplayDictionary();

            Console.WriteLine("\nDictionary File Location:");

            Console.WriteLine(
                collectionStorage.GetDictionaryFilePath()
            );

            Pause();
        }

        // SAVE COLLECTION DATA
        static void SaveCollectionData()
        {
            Console.Clear();

            Console.WriteLine(
                "========== SAVE COLLECTION DATA =========="
            );

            collectionStorage.SaveAll(gym);

            Console.WriteLine(
                "\nCollection data saved successfully!"
            );

            Pause();
        }

        static void LINQMenu()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("========== LINQ OPERATIONS ==========");
                Console.WriteLine("1. Search Member");
                Console.WriteLine("2. Show VIP Members");
                Console.WriteLine("3. Show Normal Members");
                Console.WriteLine("4. Show All Members");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("=====================================");

                Console.Write("\nChoose Option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    // 1. SEARCH MEMBER
                    case "1":
                    {
                    Console.WriteLine("\n1. Search by Member ID");
                    Console.WriteLine("2. Search by Member Name");

                    Console.Write("\nChoose Search Type: ");

                    string? searchType = Console.ReadLine();

                    if (searchType == "1")
                    {
                        Console.Write("Enter Member ID: ");

                        if (int.TryParse(
                            Console.ReadLine(), out int id))
                        {
                            var member =
                                memberQueries.SearchById(
                                    gym.Members, id);

                            if (member != null)
                            {
                                Console.WriteLine("\nMember Found!");
                                member.DisplayInfo();
                            }
                            else
                            {
                                Console.WriteLine("\nMember Not Found!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid Member ID!");
                        }
                    }
                    else if (searchType == "2")
                    {
                        Console.Write("Enter Member Name: ");
                        
                        string name = Console.ReadLine() ?? "";
                        
                        var results =
                            memberQueries.SearchByName(
                                gym.Members, name);
                        
                        if (results.Count > 0)
                        {
                            Console.WriteLine("\nSearch Results:");

                            foreach (var member in results)
                            {
                                member.DisplayInfo();
                            }

                            Console.WriteLine(
                                $"Total Found: {results.Count}");
                        }
                        else
                        {
                            Console.WriteLine("\nMember Not Found!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid Search Type!");
                    }

                    break;
                }

                // 2. SHOW VIP MEMBERS
                case "2":
                {
                    var vipMembers =
                        memberQueries.GetVIPMembers(gym.Members);

                    Console.WriteLine("\n========== VIP MEMBERS ==========");

                    if (vipMembers.Count == 0)
                    {
                        Console.WriteLine("No VIP Members Found!");
                    }
                    else
                    {
                        foreach (var member in vipMembers)
                        {
                            member.DisplayInfo();
                        }

                        Console.WriteLine(
                            $"Total VIP Members: {vipMembers.Count}");
                    }

                    break;
                }

                // 3. SHOW NORMAL MEMBERS
                case "3":
                {
                    var normalMembers =
                        memberQueries.GetNormalMembers(gym.Members);
                
                    Console.WriteLine("\n========== NORMAL MEMBERS ==========");
                
                    if (normalMembers.Count == 0)
                    {
                        Console.WriteLine("No Normal Members Found!");
                    }
                    else
                    {
                        foreach (var member in normalMembers)
                        {
                            member.DisplayInfo();
                        }
                
                        Console.WriteLine(
                            $"Total Normal Members: {normalMembers.Count}");
                    }
                
                    break;
                }

                // 4. SHOW ALL MEMBERS
                case "4":
                {
                    var allMembers =
                        memberQueries.GetAllMembers(gym.Members);

                    Console.WriteLine("\n========== ALL GYM MEMBERS ==========");

                    if (allMembers.Count == 0)
                    {
                        Console.WriteLine("No Members Found!");
                    }
                    else
                    {
                        foreach (var member in allMembers)
                        {
                            member.DisplayInfo();
                        }

                        Console.WriteLine(
                            $"Total Members: {allMembers.Count}");
                    }

                    break;
                }

                // BACK TO MAIN MENU
                case "0":
                    return;

                default:
                    Console.WriteLine("Invalid Option!");
                    break;
            }

            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }

        // PAUSE
        static void Pause()
        {
            Console.WriteLine("\nPress Enter to continue...");

            Console.ReadLine();
        }
    }
}
