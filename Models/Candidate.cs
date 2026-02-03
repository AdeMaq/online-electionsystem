namespace OnlineElectionSystem.Models
{
    public class Candidate
    {
        public int CandidateId { get; set; } // Primary Key
        public string Name { get; set; }
        public int Age { get; set; }
        public string Education { get; set; }
        public string CNIC { get; set; } // Unique
        public string Party { get; set; }
        public string Logo { get; set; } // Nullable
        public string ProfilePicture { get; set; } // Nullable
        public int VoteCount { get; set; } = 0; // Default Value
        public string Manifesto { get; set; } // Nullable
        public int ElectionId { get; set; } // Foreign Key
    }
}
