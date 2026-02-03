using OnlineElectionSystem.Models;

namespace OnlineElectionSystem.DataAccess.Interfaces
{
    public interface ICandidateRepository
    {
        bool IncrementVoteCount(int candidateId);
        int GetVoteCount(int candidateId);
        Candidate GetCandidateById(int candidateId);
     
        void InsertCandidate(Candidate candidate);
        void DeleteCandidate(int candidateId);
        // Register a candidate (we'll assume registration is adding a candidate)
      
    }
}
