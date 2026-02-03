using OnlineElectionSystem.Models;

namespace OnlineElectionSystem.DataAccess.Interfaces
{
    public interface IVoteRepository
    {
        bool RecordVote(Vote vote);
        Vote GetVoteDetails(int voteId);
        List<Vote> GetVotesByElection(int electionId);
        List<Vote> GetVotesByCandidate(int candidateId);
        bool IsVoter(string email);
        Vote GetVoteById(int voteId);
        int GetVoterIdByVoteId(int voteId);
        bool InsertUserAsAVoter(int userId);
      
    }


}
