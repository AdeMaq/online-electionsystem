using OnlineElectionSystem.DataAccess.Interfaces;
using OnlineElectionSystem.Models;
using Microsoft.Data.SqlClient;
namespace OnlineElectionSystem.DataAccess
{
    public class CandidateRepository : ICandidateRepository
    {
        private string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=SDA-OES-DB;Integrated Security=True;";

     
        public int GetVoteCount(int candidateId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                int votesCount = 0;
                connection.Open();
                string query = "SELECT VoteCount FROM Candidates WHERE CandidateId = @candidateId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@candidateId", candidateId);
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        votesCount = reader.GetInt32(0);
                    }
                    return votesCount;
                }
            }
        }

        public bool IncrementVoteCount(int candidateId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                int votesCount = GetVoteCount(candidateId);
                connection.Open();
                string query = "UPDATE Candidates SET VoteCount = @updatedVotes WHERE CandidateId = @candidateId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@updatedVotes", votesCount + 1);
                    command.Parameters.AddWithValue("@candidateId", candidateId);


                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
        public Candidate GetCandidateById(int candidateId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                List<Candidate> candidates = new List<Candidate>();
                connection.Open();
                string query = "SELECT * FROM Candidates WHERE CandidateId = @candidateId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CandidateId", candidateId);
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Candidate candidate = new Candidate
                                {
                                    CandidateId = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Age = reader.GetInt32(2),
                                    Education = reader.GetString(3),
                                    CNIC = reader.GetString(4),
                                    Party = reader.GetString(5),
                                    Logo = reader.GetString(6),
                                    ProfilePicture = reader.GetString(7),
                                    VoteCount = reader.GetInt32(8),
                                    Manifesto = reader.GetString(9),
                                    ElectionId = reader.GetInt32(10)
                                };
                                return candidate;

                            }
                        }

                    }
                    return null;
                }
            }
        }


        public void InsertCandidate(Candidate candidate)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Candidates (Name, Age, Education, CNIC, Party, Logo, ProfilePicture, VoteCount, Manifesto, ElectionId) VALUES (@Name, @Age, @Education, @CNIC, @Party, @Logo, @ProfilePicture, @VoteCount, @Manifesto, @ElectionId)";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", candidate.Name);
                    command.Parameters.AddWithValue("@Age", candidate.Age);
                    command.Parameters.AddWithValue("@Education", candidate.Education);
                    command.Parameters.AddWithValue("@CNIC", candidate.CNIC);
                    command.Parameters.AddWithValue("@Party", candidate.Party);
                    command.Parameters.AddWithValue("@Logo", candidate.Logo);
                    command.Parameters.AddWithValue("@ProfilePicture", candidate.ProfilePicture);
                    command.Parameters.AddWithValue("@VoteCount", candidate.VoteCount);
                    command.Parameters.AddWithValue("@Manifesto", candidate.Manifesto);
                    command.Parameters.AddWithValue("@ElectionId", candidate.ElectionId);

                    command.ExecuteNonQuery();
                }
            }
        }


        // Delete a candidate by their ID
        public void DeleteCandidate(int candidateId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = "DELETE FROM Candidates WHERE CandidateId = @CandidateId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CandidateId", candidateId);
                    command.ExecuteNonQuery();
                }
            }
        }


    }
}
