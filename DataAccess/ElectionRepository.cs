using Microsoft.Data.SqlClient;
using OnlineElectionSystem.DataAccess.Interfaces;
using OnlineElectionSystem.Models;
namespace OnlineElectionSystem.DataAccess.Repositories
{
    public class ElectionRepository:IElectionRepository
    {
        private string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=SDA-OES-DB;Integrated Security=True;";

        public Election GetElectionById(int electionId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Elections WHERE ElectionId = @ElectionId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ElectionId", electionId);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Election
                            {
                                ElectionId = (int)reader["ElectionId"],
                                Name = reader["Name"].ToString(),
                                StartDate = (DateTime)reader["StartDate"],
                                EndDate = (DateTime)reader["EndDate"],
                                Status = reader["Status"].ToString(),
                                Candidates = new List<Candidate>()
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<Election> GetAllElections()
        {
            var elections = new List<Election>();

            using (var connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Elections";
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            elections.Add(new Election
                            {
                                ElectionId = (int)reader["ElectionId"],
                                Name = reader["Name"].ToString(),
                                StartDate = (DateTime)reader["StartDate"],
                                EndDate = (DateTime)reader["EndDate"],
                                Status = reader["Status"].ToString()
                            });
                        }
                    }
                }
            }
            return elections;
        }
        public void UpdateElectionDetails(Election election)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Elections 
                             SET Name = @Name, StartDate = @StartDate, EndDate = @EndDate, Status = @Status 
                             WHERE ElectionId = @ElectionId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ElectionId", election.ElectionId);
                    command.Parameters.AddWithValue("@Name", election.Name);
                    command.Parameters.AddWithValue("@StartDate", election.StartDate);
                    command.Parameters.AddWithValue("@EndDate", election.EndDate);
                    command.Parameters.AddWithValue("@Status", election.Status);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void CloseElection(int electionId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Elections 
                             SET Status = 'Completed', EndDate = @EndDate 
                             WHERE ElectionId = @ElectionId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ElectionId", electionId);
                    command.Parameters.AddWithValue("@EndDate", DateTime.Now);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
        public void StartElection(int electionId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Elections 
                         SET Status = 'Ongoing', StartDate = @StartDate 
                         WHERE ElectionId = @ElectionId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ElectionId", electionId);
                    command.Parameters.AddWithValue("@StartDate", DateTime.Now);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Candidate> GetCandidatesByElectionId(int electionId)
        {
            var candidates = new List<Candidate>();

            using (var connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Candidates WHERE ElectionId = @ElectionId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ElectionId", electionId);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            candidates.Add(new Candidate
                            {
                                CandidateId = (int)reader["CandidateId"],
                                Name = reader["Name"].ToString(),
                                Age = (int)reader["Age"],
                                Education = reader["Education"].ToString(),
                                CNIC = reader["CNIC"].ToString(),
                                Party = reader["Party"].ToString(),
                                Logo = reader["Logo"].ToString(),
                                ProfilePicture = reader["ProfilePicture"].ToString(),
                                VoteCount = (int)reader["VoteCount"],
                                Manifesto = reader["Manifesto"].ToString(),
                                ElectionId = (int)reader["ElectionId"]
                            });

                        }
                    }
                }
            }

            return candidates;
        }

        public List<Vote> GetVotesByElectionId(int electionId)
        {
            var votes = new List<Vote>();

            using (var connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Votes WHERE ElectionId = @ElectionId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ElectionId", electionId);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            votes.Add(new Vote
                            {
                                VoteId = (int)reader["VoteId"],
                                VoterId = (int)reader["VoterId"],
                                CandidateId = (int)reader["CandidateId"],
                                ElectionId = (int)reader["ElectionId"],
                                CastDateTime = (DateTime)reader["CastDateTime"]
                            });
                        }
                    }
                }
            }

            return votes;
        }
        public string CheckElectionStatus(int electionId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT Status FROM Elections WHERE ElectionId = @ElectionId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ElectionId", electionId);

                    connection.Open();
                    return command.ExecuteScalar()?.ToString();
                }
            }
        }
        //delete the election
        public void DeleteElection(int electionId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Elections WHERE ElectionId = @ElectionId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ElectionId", electionId);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void InsertElection(Election election)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Elections (Name, StartDate, EndDate, Status) 
                             VALUES (@Name, @StartDate, @EndDate, @Status)";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", election.Name);
                    command.Parameters.AddWithValue("@StartDate", election.StartDate);
                    command.Parameters.AddWithValue("@EndDate", election.EndDate);
                    command.Parameters.AddWithValue("@Status", election.Status);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
        public bool IsVoterVotedInThisElection(int voterId, int electionId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Votes WHERE ElectionId = @electionId and VoterId = @voterId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@electionId", electionId);
                    command.Parameters.AddWithValue("@voterId", voterId);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        return true;
                    }
                }
            }
            return false;

        }

    }

}
