using OnlineElectionSystem.DataAccess.Interfaces;
using OnlineElectionSystem.EventManagement.Interfaces;
using OnlineElectionSystem.Models;
namespace OnlineElectionSystem.EventManagement.EventHandlers
{
    public class ElectionEventHandler:IElectionEventHandler
    {
        private readonly IElectionRepository _electionRepository;
        public ElectionEventHandler(IElectionRepository electionRepository)
        {
            _electionRepository = electionRepository;                       
        }
        public void StartElection(int electionId)
        {
            _electionRepository.StartElection(electionId);
        }
        public void EndElection(int electionId)
        {
            _electionRepository.CloseElection(electionId);
        }
        public void UpdateElection(Election election)
        {
            _electionRepository.UpdateElectionDetails(election);
        }
        public void ScheduleElection(Election election)
        {
            _electionRepository.InsertElection(election);
        }
    }
}
