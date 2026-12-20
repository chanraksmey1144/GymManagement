using System.Text;
using System.Text.Json;
using GymManagement.Models;

namespace GymManagement.Services
{
    public class TelegramService
    {
        private static readonly HttpClient httpClient = new HttpClient();

        private readonly string botToken =
            Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN") ?? "";

        private readonly string chatId =
            Environment.GetEnvironmentVariable("TELEGRAM_CHAT_ID") ?? "";

        public bool SendMemberNotification(Member member)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(botToken) ||
                    string.IsNullOrWhiteSpace(chatId))
                {
                    Console.WriteLine("Telegram configuration is missing!");
                    return false;
                }

                string message = $@"
                    🏋️ GYM MANAGEMENT SYSTEM
                    
                    🆕 New Member Registered!
                    
                    Member ID: {member.MemberId}
                    Member Code: {member.MemberCode}
                    Name: {member.FirstName} {member.LastName}
                    Gender: {member.Gender}
                    Phone: {member.Phone}
                    Email: {member.Email}
                    Membership: {member.GetMembershipType()}
                    Annual Fee: ${member.CalculateAnnualFee():0.00}
                    Join Date: {member.JoinDate:yyyy-MM-dd}
                    Status: {(member.IsActive ? "Active" : "Inactive")}
                    
                    Thank you!
                    ";

                string url =
                    $"https://api.telegram.org/bot{botToken}/sendMessage";

                var payload = new
                {
                    chat_id = chatId,
                    text = message
                };

                string json = JsonSerializer.Serialize(payload);

                using var content = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json"
                );

                var response = httpClient
                    .PostAsync(url, content)
                    .GetAwaiter()
                    .GetResult();

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Telegram notification sent successfully!");
                    return true;
                }

                string error = response.Content
                    .ReadAsStringAsync()
                    .GetAwaiter()
                    .GetResult();

                Console.WriteLine("Telegram Error: " + error);

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Telegram Error: " + ex.Message);
                return false;
            }
        }
    }
}