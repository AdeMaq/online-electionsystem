using OnlineElectionSystem.Models;

namespace OnlineElectionSystem.EventManagement.Interfaces
{
    public interface IVoteEventHandler
    {
        void OnVoteCast(Vote vote);
    }

}
