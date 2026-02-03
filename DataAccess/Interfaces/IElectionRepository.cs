using OnlineElectionSystem.Models;

namespace OnlineElectionSystem.DataAccess.Interfaces
{
    public interface IElectionRepository
    {
        string CheckElectionStatus(int electionId);
        List<Vote> GetVotesByElectionId(int electionId);
        List<Candidate> GetCandidatesByElectionId(int electionId);
        void StartElection(int electionId);
        void CloseElection(int electionId);
        void UpdateElectionDetails(Election election);
        List<Election> GetAllElections();
        Election GetElectionById(int electionId);
        void InsertElection(Election election);
        void DeleteElection(int electionId);
        bool IsVoterVotedInThisElection(int voterId, int electionId);
    }
}
