using OnlineElectionSystem.DataAccess.Interfaces;
using OnlineElectionSystem.Models;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace OnlineElectionSystem.DataAccess
{
    
    public class VoteRepository : IVoteRepository
    {
        private string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=SDA-OES-DB;Integrated Security=True;";

        

        // Record a vote in the database
        public bool RecordVote(Vote vote)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "INSERT INTO Votes (VoterId, CandidateId, ElectionId, CastDateTime) VALUES (@VoterId, @CandidateId, @ElectionId, @CastDateTime)";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@VoterId", vote.VoterId);
                        command.Parameters.AddWithValue("@CandidateId", vote.CandidateId);
                        command.Parameters.AddWithValue("@ElectionId", vote.ElectionId);
                        command.Parameters.AddWithValue("@CastDateTime", DateTime.UtcNow);

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
          
              return false;
            
        }

        // Get the details of a vote by its ID
        public Vote GetVoteDetails(int voteId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Votes WHERE VoteId = @VoteId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@VoteId", voteId);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Vote vote = new Vote { VoteId = voteId , VoterId = Convert.ToInt32(reader["VoterId"]) , CandidateId = Convert.ToInt32(reader["CandidateId"]), ElectionId = Convert.ToInt32(reader["ElectionId"]), CastDateTime = Convert.ToDateTime(reader["CastDateTime"]) };
                            return vote;
                        }
                    }
                }
            }

            return null;
        }

        // Get all votes by Election ID
        public List<Vote> GetVotesByElection(int electionId)
        {
            var votes = new List<Vote>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Votes WHERE ElectionId = @ElectionId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ElectionId", electionId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Vote vote = new Vote { VoteId = Convert.ToInt32(reader["VoteId"]), VoterId = Convert.ToInt32(reader["VoterId"]), CandidateId = Convert.ToInt32(reader["CandidateId"]), ElectionId = electionId, CastDateTime = Convert.ToDateTime(reader["CastDateTime"]) };
                            votes.Add(vote);
                          
                        }
                    }
                }
            }

            return votes;
        }

        // Get all votes by Candidate ID
        public List<Vote> GetVotesByCandidate(int candidateId)
        {
            var votes = new List<Vote>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Votes WHERE CandidateId = @CandidateId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CandidateId", candidateId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Vote vote = new Vote { VoteId = Convert.ToInt32(reader["VoteId"]), VoterId = Convert.ToInt32(reader["VoterId"]), CandidateId = Convert.ToInt32(reader["CandidateId"]), ElectionId = Convert.ToInt32(reader["ElectionId"]), CastDateTime = Convert.ToDateTime(reader["CastDateTime"]) };
                            votes.Add(vote);
                        }
                    }
                }
            }

            return votes;
        }

        // Check if the user is a valid voter
        public bool IsVoter(string email)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Email = @Email AND Role = 'Voter'";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);
                    int count = (int)command.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        // Get a vote by its ID
        public Vote GetVoteById(int voteId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Votes WHERE VoteId = @VoteId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@VoteId", voteId);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Vote vote = new Vote {VoteId = reader.GetInt32(0), VoterId = reader.GetInt32(1), CandidateId = reader.GetInt32(2), ElectionId = reader.GetInt32(3), CastDateTime = reader.GetDateTime(4) };
                            return vote;
                        }
                    }
                }
            }

            return null;
        }
        public int GetVoterIdByVoteId(int voteId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Votes WHERE VoteId = @VoteId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@VoteId", voteId);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int voterId = Convert.ToInt32(reader["VoterId"]);
                            return voterId;
                        }
                    }
                }
            }
            return -1;
        }
        public bool InsertUserAsAVoter(int userId)
        {

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "INSERT INTO Voters (UserId) VALUES (@userId)";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", userId);
                       

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return false;
        }


    }

}
