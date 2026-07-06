using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using RazorClubPortal.Pages.Club;

namespace RazorClubPortal.Pages.Members
{
    public class CreateModel : PageModel
    {
        public member member = new member();
        public List<club> Clubs = new();

        public string errorMessage = "";
        public string successMessage = "";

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
            if (int.TryParse(Request.Query["ClubId"], out int cid))
            {
                member.ClubId = cid;
            }
        }

        public void OnPost()
        {
            member.FullName = Request.Form["FullName"];
            member.Email = Request.Form["Email"];
            
            if (int.TryParse(Request.Form["ClubId"], out int parsedId))
            {
                member.ClubId = parsedId;
            }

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

                    string sql = "INSERT INTO Members(FullName,Email,ClubID) VALUES(@FullName,@Email,@ClubID)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@FullName", member.FullName);
                        command.Parameters.AddWithValue("@Email", member.Email);
                        command.Parameters.AddWithValue("@ClubID", member.ClubId);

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

            string userRole = HttpContext.Session.GetString("UserRole") ?? "";
            if (userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("/Members/Index");
            }
            else
            {
                Response.Redirect("/Clubs/Index");
            }
        }
    }
}
