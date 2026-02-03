using OnlineElectionSystem.Models;

namespace OnlineElectionSystem.EventManagement.Interfaces
{
    public interface IAdminEventHandler
    {

        void HandleRegisterForCandidateEvent(Candidate candidate);
        void HandleWithdrawFromCandidateEvent(int candidateId);
        void HandleCreateElectionEvent(Election election);
        void HandleUpdateElectionEvent(Election election);
        void HandleDeleteElectionEvent(int electionId);
       // void ScheduleTrigger(DateTime triggerTime, Action action);
    }
}
