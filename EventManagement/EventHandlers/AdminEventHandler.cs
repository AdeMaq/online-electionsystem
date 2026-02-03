using OnlineElectionSystem.DataAccess.Interfaces;
using OnlineElectionSystem.EventManagement.Interfaces;
using OnlineElectionSystem.Models;

namespace OnlineElectionSystem.EventManagement.EventHandlers
{
    public class AdminEventHandler : IAdminEventHandler
    {
        private readonly ICandidateRepository _candidateRepository;
        private readonly IElectionRepository _electionRepository;
        public AdminEventHandler(ICandidateRepository candidateRepository, IElectionRepository electionRepository)
        {
            _candidateRepository = candidateRepository;
            _electionRepository = electionRepository;
        }
        public void HandleRegisterForCandidateEvent(Candidate candidate)
        {
            Console.WriteLine($"Candidate with ID has registered for election.");
            _candidateRepository.InsertCandidate(candidate);
           
        }
        public void HandleWithdrawFromCandidateEvent(int candidateId)
        {
            _candidateRepository.DeleteCandidate(candidateId);
            Console.WriteLine($"Candidate with ID {candidateId} has withdrawn from the election.");
        }
        public void HandleCreateElectionEvent(Election election)
        {
            _electionRepository.InsertElection(election);
            Console.WriteLine($"Election '{election.Name}' is scheduled to start at {election.StartDate}.");
            //ScheduleTrigger(election.StartDate, () =>
            //{
            //    Console.WriteLine($"Election '{election.Name}' has started at {DateTime.Now}.");
            //});
        }
      

        public void HandleUpdateElectionEvent(Election election)
        {
            _electionRepository.UpdateElectionDetails(election);
            Console.WriteLine($"Election '{election.Name}' has been updated.");
        }
        public void HandleDeleteElectionEvent(int electionId)
        {
            _electionRepository.DeleteElection(electionId);
            Console.WriteLine($"Election with ID '{electionId}' is scheduled to stop.");
            //DateTime endTime = DateTime.Now.AddSeconds(10); 
            //ScheduleTrigger(endTime, () =>
            //{
            //    Console.WriteLine($"Election with ID '{electionId}' has ended at {DateTime.Now}.");
            //});
        }
        //private void ScheduleTrigger(DateTime triggerTime, Action action)
        //{
        //    TimeSpan delay = triggerTime - DateTime.Now;

        //    if (delay <= TimeSpan.Zero)
        //    {
        //        Console.WriteLine("The trigger time has already passed.");
        //        return;
        //    }

        //    Task.Delay(delay).ContinueWith(_ =>
        //    {
        //        action();
        //    });
        //}

        //void IAdminEventHandler.ScheduleTrigger(DateTime triggerTime, Action action)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
