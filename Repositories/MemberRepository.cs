using MySqlConnector;
using GymManagement.Models;
using GymManagement.Database;

namespace GymManagement.Repositories
{
    public class MemberRepository
    {
        private readonly DatabaseConnection db =
            new DatabaseConnection();

        public bool Insert(Member member)
        {
            try
            {
                using var connection = db.GetConnection();
                connection.Open();

                string sql = @"
                    INSERT INTO members
                    (
                        MemberCode,
                        FirstName,
                        LastName,
                        Gender,
                        DateOfBirth,
                        Phone,
                        Email,
                        Address,
                        MembershipType,
                        AnnualFee,
                        IsActive
                    )
                    VALUES
                    (
                        @MemberCode,
                        @FirstName,
                        @LastName,
                        @Gender,
                        @DateOfBirth,
                        @Phone,
                        @Email,
                        @Address,
                        @MembershipType,
                        @AnnualFee,
                        @IsActive
                    )";

                using var command = new MySqlCommand(sql, connection);

                command.Parameters.AddWithValue("@MemberCode", member.MemberCode);
                command.Parameters.AddWithValue("@FirstName", member.FirstName);
                command.Parameters.AddWithValue("@LastName", member.LastName);
                command.Parameters.AddWithValue("@Gender", member.Gender);
                command.Parameters.AddWithValue("@DateOfBirth", member.DateOfBirth.Date);
                command.Parameters.AddWithValue("@Phone", member.Phone);
                command.Parameters.AddWithValue("@Email", member.Email);
                command.Parameters.AddWithValue("@Address", member.Address);
                command.Parameters.AddWithValue("@MembershipType", member.GetMembershipType());
                command.Parameters.AddWithValue("@AnnualFee", member.CalculateAnnualFee());
                command.Parameters.AddWithValue("@IsActive", member.IsActive);

                int result = command.ExecuteNonQuery();

                return result > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Database Insert Error: " + ex.Message);
                return false;
            }
        }
    }
}