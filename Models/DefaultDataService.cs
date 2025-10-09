using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using static HW_02.Models.Pet;

namespace HW_02.Models
{
    public class DefaultDataService
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["PetStoreDB"].ConnectionString;

        public List<Pet> GetAllPets()// Gets all pets from the sql Pet table as a list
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
                LEFT JOIN PetImages i ON p.PetID = i.PetID"; //sql code to read rows by coloumn names
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read()) // actually reads the table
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
               u.FullName AS AdoptedBy, u.PhoneNumber,
               i.ImageData, i.FileType
        FROM Pet p
        INNER JOIN Adoptions a ON p.PetID = a.PetID
        INNER JOIN Users u ON a.UserID = u.UserID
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
                        FileType = reader["FileType"].ToString(),
                        FullName = reader["AdoptedBy"].ToString(),
                        PhoneNumber = reader["PhoneNumber"].ToString()
                    });
                }
            }

            return pets;
        }

        public List<string> GetFullNames() // Gets The fullname from user table, this makes it easier for drowpdowns
        {
            var list = new List<string>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT DISTINCT FullName FROM Users";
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
                string query = "SELECT DISTINCT PhoneNumber FROM Users WHERE FullName = @FullName"; /* get the phone number based on the full
                 name*/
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

        public List<string> GetTypes() // from the Pet table, it reads the type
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

        public List<string> GetBreeds(string type)// retrieves breed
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
                    sql = "SELECT DISTINCT Breed FROM Pet WHERE Type = @Type ORDER BY Breed"; // filters breed by type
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

        public List<string> GetLocations() // gets the loaction of pet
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
            return new List<string> { "Male", "Female" }; // doesnt read from table but creates list relevant to it
        }

        public int InsertPet(Pet pet) // when a pet is added to the table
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

        // ------------------------------------------------------------------------------------


        public List<PetPost> GetAllPosts()
        {
            var posts = new List<PetPost>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT FullName, PhoneNumber FROM Users";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    posts.Add(new PetPost
                    {
                        FullName = reader["FullName"].ToString(),
                        PhoneNumber = reader["PhoneNumber"].ToString()
                    });
                }
            }
            return posts;
        }

        public void AddAdoption(int petId, string fullName, string phoneNumber)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Step 1: Get the UserID from Users table
                string getUserQuery = "SELECT UserID FROM Users WHERE FullName=@FullName AND PhoneNumber=@PhoneNumber";
                SqlCommand getUserCmd = new SqlCommand(getUserQuery, conn);
                getUserCmd.Parameters.AddWithValue("@FullName", fullName);
                getUserCmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);

                object result = getUserCmd.ExecuteScalar();

                if (result == null)
                {
                    throw new Exception("User not found. Cannot proceed with adoption.");
                }

                int userId = Convert.ToInt32(result);

                // Step 2: Insert into Adoptions table
                string insert = "INSERT INTO Adoptions (PetID, UserID) VALUES (@PetID, @UserID)";
                SqlCommand insertCmd = new SqlCommand(insert, conn);
                insertCmd.Parameters.AddWithValue("@PetID", petId);
                insertCmd.Parameters.AddWithValue("@UserID", userId);

                insertCmd.ExecuteNonQuery();

                // Step 3: Update pet status
                string update = "UPDATE Pet SET Availability='Adopted' WHERE PetID=@PetID";
                SqlCommand updateCmd = new SqlCommand(update, conn);
                updateCmd.Parameters.AddWithValue("@PetID", petId);

                updateCmd.ExecuteNonQuery();
            }
        }

        public List<Pet> GetUsers()
        {
            var users = new List<Pet>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT UserID,FullName, PhoneNumber FROM Users";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    users.Add(new Pet
                    {
                        UserID = (int)reader["UserID"],
                        FullName = reader["FullName"].ToString(),
                        PhoneNumber = reader["PhoneNumber"].ToString()
                    });
                }
            }

            return users;
        }

        public List<Donation> GetDonations()
        {
            var donations = new List<Donation>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT DonoteID, FullName, PhoneNumber, Amount, DonoteDate FROM Donations";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    donations.Add(new Donation
                    {
                        DonationId = (int)reader["DonoteID"],
                        FullName = reader["FullName"].ToString(),
                        PhoneNumber = reader["PhoneNumber"].ToString(),
                        Amount = (decimal)reader["Amount"],
                        DateDonated = (DateTime)reader["DonoteDate"]
                    });
                }
            }

            return donations;
        }

        public void SaveDonation(Donation donation)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Donations (FullName, PhoneNumber, Amount, DonoteDate) VALUES (@FullName, @PhoneNumber, @Amount, @DonoteDate)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FullName", donation.FullName);
                cmd.Parameters.AddWithValue("@PhoneNumber", donation.PhoneNumber);
                cmd.Parameters.AddWithValue("@Amount", donation.Amount);
                cmd.Parameters.AddWithValue("@DonoteDate", donation.DateDonated);

                cmd.ExecuteNonQuery();
            }
        }

        public void InsertUser(string fullName, string phoneNumber)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO Users (FullName, PhoneNumber) 
                       VALUES (@FullName, @PhoneNumber)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                    cmd.ExecuteNonQuery();
                }
            }
        }


    }

}