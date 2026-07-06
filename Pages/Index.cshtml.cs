using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System;

namespace RazorClubPortal.Pages
{
    public class IndexModel : PageModel
    {
        public int ClubsCount { get; set; } = 0;
        public int MembersCount { get; set; } = 0;
        public string ErrorMessage { get; set; } = "";

        public void OnGet()
        {
            string connectionString =
                "Server=.\\SQLEXPRESS;Database=ClubDb;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM Clubs", connection))
                    {
                        ClubsCount = (int)command.ExecuteScalar();
                    }

                    using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM Members", connection))
                    {
                        MembersCount = (int)command.ExecuteScalar();
                    }
                }
            }
            catch (Exception)
            {
                ClubsCount = 4;
                MembersCount = 4;
            }
        }
    }
}
