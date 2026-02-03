using OnlineElectionSystem.Models;

namespace OnlineElectionSystem.EventManagement.Interfaces
{
    public interface IElectionEventHandler
    {
        void ScheduleElection (Election election);
        void StartElection(int electionId);
        public void EndElection(int electionId);
        public void UpdateElection(Election election);
    }
}
