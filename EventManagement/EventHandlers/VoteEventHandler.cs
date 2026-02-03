using OnlineElectionSystem.DataAccess.Interfaces;
using OnlineElectionSystem.EventManagement.Interfaces;
using OnlineElectionSystem.Models;

namespace OnlineElectionSystem.EventManagement.EventHandlers
{
    public class VoteEventHandler:IVoteEventHandler
    {
        private readonly IVoteRepository _voteRepository;
        private readonly ICandidateRepository _candidateRepository;

        public VoteEventHandler(IVoteRepository voteRepository, ICandidateRepository candidateRepository)
        {
            _voteRepository = voteRepository;
            _candidateRepository = candidateRepository;
        }

        public void OnVoteCast(Vote vote)
        {
           // var vote = (Vote)eventData;

            _voteRepository.RecordVote(vote);
            _candidateRepository.IncrementVoteCount(vote.CandidateId);
        }
    }

}
