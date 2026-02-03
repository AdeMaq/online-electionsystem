using Microsoft.Data.SqlClient;
using OnlineElectionSystem.DataAccess.Interfaces;
using OnlineElectionSystem.DataAccess.Repositories;
using OnlineElectionSystem.Models;
using System;
using System.Collections.Generic;

namespace OnlineElectionSystem.DataAccess
{
    public class UserRepository : IUserRepository
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=SDA-OES-DB;Integrated Security=True;";

        public void InsertUser(User user)
        {
            if (user.Role != "Admin" && user.Role != "Voter")
            {
                throw new ArgumentException("Role must be either 'Admin' or 'Voter'.");
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Users (Name, Email, Password, CNIC, DOB, Role) VALUES (@Name, @Email, @Password, @CNIC, @DOB, @Role)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add(new SqlParameter("@Name", user.Name));
                    command.Parameters.Add(new SqlParameter("@Email", user.Email));
                    command.Parameters.Add(new SqlParameter("@Password", user.Password));
                    command.Parameters.Add(new SqlParameter("@CNIC", user.CNIC));
                    command.Parameters.Add(new SqlParameter("@DOB", user.DOB));
                    command.Parameters.Add(new SqlParameter("@Role", user.Role));

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateUser(User user)
        {
            if (user.Role != "Admin" && user.Role != "Voter")
            {
                throw new ArgumentException("Role must be either 'Admin' or 'Voter'.");
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "UPDATE Users SET Name = @Name, Email = @Email, Password = @Password, CNIC = @CNIC, DOB = @DOB, Role = @Role WHERE UserId = @UserId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add(new SqlParameter("@Name", user.Name));
                    command.Parameters.Add(new SqlParameter("@Email", user.Email));
                    command.Parameters.Add(new SqlParameter("@Password", user.Password));
                    command.Parameters.Add(new SqlParameter("@CNIC", user.CNIC));
                    command.Parameters.Add(new SqlParameter("@DOB", user.DOB));
                    command.Parameters.Add(new SqlParameter("@Role", user.Role));
                    command.Parameters.Add(new SqlParameter("@UserId", user.UserId));

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public User GetUserById(int userId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Users WHERE UserId = @UserId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add(new SqlParameter("@UserId", userId));

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserId = Convert.ToInt32(reader["UserId"]),
                                Name = reader["Name"].ToString(),
                                Email = reader["Email"].ToString(),
                                Password = reader["Password"].ToString(),
                                CNIC = reader["CNIC"].ToString(),
                                DOB = Convert.ToDateTime(reader["DOB"]),
                                Role = reader["Role"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }
        public User GetUserByEmail(string email)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Users WHERE Email = @email";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add(new SqlParameter("@email", email));

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserId = Convert.ToInt32(reader["UserId"]),
                                Name = reader["Name"].ToString(),
                                Email = reader["Email"].ToString(),
                                Password = reader["Password"].ToString(),
                                CNIC = reader["CNIC"].ToString(),
                                DOB = Convert.ToDateTime(reader["DOB"]),
                                Role = reader["Role"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT UserId, Name, Email, Password, CNIC, DOB, Role FROM Users";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                User user = new User
                                {
                                    UserId = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Email = reader.IsDBNull(2) ? null : reader.GetString(2),
                                    Password = reader.GetString(3),
                                    CNIC = reader.GetString(4),
                                    DOB = reader.GetDateTime(5),
                                    Role = reader.GetString(6)
                                };
                                users.Add(user);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while fetching users from the database.", ex);
            }

            return users;
        }

        public void DeleteUser(int userId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Users WHERE UserId = @UserId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add(new SqlParameter("@UserId", userId));

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public bool IsAdmin(string email)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Users WHERE Email = @Email AND Role = 'Admin'";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add(new SqlParameter("@Email", email));

                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
            }
        }


        public List<User> GetUsersByRole(string role)
        {
            List<User> users = new List<User>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT UserId, Name, Email, Password, CNIC, DOB, Role FROM Users WHERE Role = @Role";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(new SqlParameter("@Role", role));

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                User user = new User
                                {
                                    UserId = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Email = reader.IsDBNull(2) ? null : reader.GetString(2),
                                    Password = reader.GetString(3),
                                    CNIC = reader.GetString(4),
                                    DOB = reader.GetDateTime(5),
                                    Role = reader.GetString(6)
                                };
                                users.Add(user);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error while fetching users from the database.", ex);
            }

            return users;
        }
        public bool ValidateUser(string email, string password)
        {
            var user = GetUserByEmail(email);
            if (user == null)
            {
                return false;
            }
            return user.Password == password;
        }
        public int GetVoterIdByUserId(int  userId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT VoterId FROM Voters WHERE UserId = @userId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add(new SqlParameter("@userId", userId));

                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        return reader.GetInt32(0);
                    }
                }
                return -1;
            }
        }



    }
}
