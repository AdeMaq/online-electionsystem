using OnlineElectionSystem.Models;

namespace OnlineElectionSystem.EventManagement
{
    public interface IEventManager
    {
        bool TriggerEvent(string eventName, params object[] args);
        void Subscribe(string eventName, Delegate handler);
        //void TriggerCandidateEvent(string v, int candidateId);
        //void TriggerUpdateElectionEvent(Election election);
        //void TriggerCreateElectionEvent(Election election);
        //void TriggerDeleteElectionEvent(int electionId);
        //void TriggerDeleteElectionEvent(int electionId, DateTime endTime);
    }
}
