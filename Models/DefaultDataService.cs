using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Helpers;

namespace HW_02.Models
{
    public class DefaultDataService
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["RescuePetDB"].ConnectionString;

        public List<Pet> GetAllPets()
        {
            var pets = new List<Pet>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                SELECT p.PetID, p.PetName, p.Type, p.Breed, p.Location, p.Gender, p.Age, p.Weight,
                       p.PetStory, p.PostBy, p.Availability,
                       i.ImageData, i.FileType
                FROM Pet p
                LEFT JOIN PetImages i ON p.PetID = i.PetID";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    pets.Add(new Pet
                    {
                        PetID = (int)reader["PetID"],
                        PetName = reader["PetName"].ToString(),
                        Type = reader["Type"].ToString(),
                        Breed = reader["Breed"].ToString(),
                        Location = reader["Location"].ToString(),
                        Availability = reader["Availability"].ToString(),
                        Age = (int)reader["Age"],
                        Weight = (decimal)reader["Weight"],
                        Gender = reader["Gender"].ToString(),
                        PetStory = reader["PetStory"].ToString(),
                        PostedBy = reader["PostBy"].ToString(),
                         ImageData = reader["ImageData"] as byte[],
                        FileType = reader["FileType"].ToString()
                    });
                }
            }

            return pets;
        }

        public List<Pet> GetAdoptedPets()
        {
            var pets = new List<Pet>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                SELECT p.PetID, p.PetName, p.Type, p.Breed, p.Location, p.Gender, p.Age, p.Weight,
                       p.PetStory, p.PostBy, p.Availability,
                       i.ImageData, i.FileType
                FROM Pet p
                LEFT JOIN PetImages i ON p.PetID = i.PetID
                WHERE p.Availability = 'Adopted'";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    pets.Add(new Pet
                    {
                        PetID = (int)reader["PetID"],
                        PetName = reader["PetName"].ToString(),
                        Type = reader["Type"].ToString(),
                        Breed = reader["Breed"].ToString(),
                        Location = reader["Location"].ToString(),
                        Availability = reader["Availability"].ToString(),
                        Age = (int)reader["Age"],
                        Weight = (decimal)reader["Weight"],
                        Gender = reader["Gender"].ToString(),
                         PetStory = reader["PetStory"].ToString(),
                        PostedBy = reader["PostBy"].ToString(),
                        ImageData = reader["ImageData"] as byte[],
                        FileType = reader["FileType"].ToString()
                    });
                }
            }

            return pets;
        }
        // New <---------------------------------------------------------------------------------------------------------------->
        public List<string> GetFullNames()
        {
            var list = new List<string>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT DISTINCT FullName FROM Posts";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                    list.Add(reader["FullName"].ToString());
            }
            return list;
        }

        public List<string> GetPhoneNumbers(string fullName)
        {
            var list = new List<string>();
            if (string.IsNullOrWhiteSpace(fullName))
                return list; // nothing to query

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT DISTINCT PhoneNumber FROM Posts WHERE FullName = @FullName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            list.Add(reader["PhoneNumber"].ToString());
                    }
                }
            }
            return list;
        }

        public List<string> GetTypes()
        {
            var list = new List<string>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT DISTINCT Type FROM Pet ORDER BY Type";
                using (var cmd = new SqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(reader["Type"].ToString());
                }
            }
            return list;
        }

        public List<string> GetBreeds(string type)
        {
            var list = new List<string>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql;
                SqlCommand cmd;
                if (string.IsNullOrWhiteSpace(type))
                {
                    sql = "SELECT DISTINCT Breed FROM Pet ORDER BY Breed";
                    cmd = new SqlCommand(sql, conn);
                }
                else
                {
                    sql = "SELECT DISTINCT Breed FROM Pet WHERE Type = @Type ORDER BY Breed";
                    cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Type", type);
                }

                using (cmd)
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(reader["Breed"].ToString());
                }
            }
            return list;
        }

        public List<string> GetLocations()
        {
            var list = new List<string>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT DISTINCT Location FROM Pet";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                    list.Add(reader["Location"].ToString());
            }
            return list;
        }

        public List<string> GetGenders()
        {
            return new List<string> { "Male", "Female" }; // Hard-coded, or pull from DB if you stored it
        }

        public int InsertPet(Pet pet)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"
            INSERT INTO Pet (PetName, Type, Breed, Location, Availability, Age, Weight, Gender, PetStory, PostBy) 
            OUTPUT INSERTED.PetID
            VALUES (@PetName, @Type, @Breed, @Location, 'Available', @Age, @Weight, @Gender, @PetStory, @PostBy)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@PetName", pet.PetName);
                    cmd.Parameters.AddWithValue("@Type", pet.Type);
                    cmd.Parameters.AddWithValue("@Breed", pet.Breed);
                    cmd.Parameters.AddWithValue("@Location", pet.Location);
                    cmd.Parameters.AddWithValue("@Age", pet.Age);
                    cmd.Parameters.AddWithValue("@Weight", pet.Weight);
                    cmd.Parameters.AddWithValue("@Gender", pet.Gender);
                    cmd.Parameters.AddWithValue("@PetStory", pet.PetStory ?? "");
                    cmd.Parameters.AddWithValue("@PostBy", pet.PostedBy ?? "");

                    return (int)cmd.ExecuteScalar(); // return new PetID
                }
            }
        }

        public void InsertPost(int petId, string fullName, string phoneNumber, string location, string petName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO Posts (PetID, FullName, PhoneNumber, Location, PetName) 
                       VALUES (@PetID, @FullName, @PhoneNumber, @Location, @PetName)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@PetID", petId);
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                    cmd.Parameters.AddWithValue("@Location", location);
                    cmd.Parameters.AddWithValue("@PetName", petName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void InsertPetImage(int petId, byte[] imageData, string fileName, string fileType)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO PetImages (PetID, ImageData, FileName, FileType) 
                       VALUES (@PetID, @ImageData, @FileName, @FileType)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@PetID", petId);
                    cmd.Parameters.Add("@ImageData", SqlDbType.VarBinary).Value = imageData ?? (object)DBNull.Value;
                    cmd.Parameters.AddWithValue("@FileName", fileName ?? "");
                    cmd.Parameters.AddWithValue("@FileType", fileType ?? "image/jpeg");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // _---------------------------------------------------------------------------------------




    }
}