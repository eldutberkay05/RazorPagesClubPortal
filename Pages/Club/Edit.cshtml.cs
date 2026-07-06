using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace RazorClubPortal.Pages.Club
{
    public class EditModel : PageModel
    {
        public club club = new club();

        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
            string connectionString =
                "Server=.\\SQLEXPRESS;Database=ClubDb;Trusted_Connection=True;TrustServerCertificate=True;";

            string ID = Request.Query["ID"];

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM Clubs WHERE ID=@ID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@ID", ID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                club.Id = reader.GetInt32(0);
                                club.ClubName = reader.GetString(1);
                                club.Description = reader.IsDBNull(2) ? "" : reader.GetString(2);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }

        public void OnPost()
        {
            if (!int.TryParse(Request.Form["ID"], out int parsedId))
            {
                errorMessage = "Geçersiz kulüp ID.";
                return;
            }
            club.Id = parsedId;
            club.ClubName = Request.Form["ClubName"];
            club.Description = Request.Form["Description"];

            if (string.IsNullOrEmpty(club.ClubName))
            {
                errorMessage = "Kulüp adı zorunludur";
                return;
            }

            try
            {
                string connectionString =
                    "Server=.\\SQLEXPRESS;Database=ClubDb;Trusted_Connection=True;TrustServerCertificate=True;";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "UPDATE Clubs SET ClubName=@ClubName, Description=@Description WHERE ID=@ID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@ClubName", club.ClubName);
                        command.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(club.Description) ? DBNull.Value : club.Description);
                        command.Parameters.AddWithValue("@ID", club.Id);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return;
            }

            successMessage = "Güncelleme başarılı";
            Response.Redirect("/Clubs/Index");
        }
    }
}
