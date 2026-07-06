using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using RazorClubPortal.Pages.Club;

namespace RazorClubPortal.Pages.Members
{
    public class EditModel : PageModel
    {
        public member member = new member();
        public List<club> Clubs = new();
        public string errorMessage = "";

        private void LoadClubs()
        {
            string connectionString =
                "Server=.\\SQLEXPRESS;Database=ClubDb;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT Id, ClubName FROM Clubs";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var c = new club();
                                c.Id = reader.GetInt32(0);
                                c.ClubName = reader.GetString(1);
                                Clubs.Add(c);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Kulüpler yüklenirken hata oluştu: " + ex.Message;
            }
        }

        public void OnGet()
        {
            LoadClubs();

            string connectionString =
                "Server=.\\SQLEXPRESS;Database=ClubDb;Trusted_Connection=True;TrustServerCertificate=True;";

            string ID = Request.Query["ID"];

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM Members WHERE ID=@ID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@ID", ID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                member.Id = reader.GetInt32(0);
                                member.FullName = reader.GetString(1);
                                member.Email = reader.GetString(2);
                                member.ClubId = reader.GetInt32(3);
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
            if (!int.TryParse(Request.Form["Id"], out int parsedId))
            {
                errorMessage = "Geçersiz üye ID.";
                return;
            }
            member.Id = parsedId;
            member.FullName = Request.Form["FullName"];
            member.Email = Request.Form["Email"];
            member.ClubId = int.Parse(Request.Form["ClubID"]);

            if (string.IsNullOrEmpty(member.FullName) || string.IsNullOrEmpty(member.Email))
            {
                errorMessage = "Tüm alanlar zorunludur";
                LoadClubs();
                return;
            }

            try
            {
                string connectionString =
                    "Server=.\\SQLEXPRESS;Database=ClubDb;Trusted_Connection=True;TrustServerCertificate=True;";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "UPDATE Members SET FullName=@FullName, Email=@Email, ClubID=@ClubID WHERE ID=@ID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@FullName", member.FullName);
                        command.Parameters.AddWithValue("@Email", member.Email);
                        command.Parameters.AddWithValue("@ClubID", member.ClubId);
                        command.Parameters.AddWithValue("@ID", member.Id);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                LoadClubs();
                return;
            }

            Response.Redirect("/Members/Index");
        }
    }
}
