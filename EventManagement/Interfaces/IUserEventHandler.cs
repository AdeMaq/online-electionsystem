using OnlineElectionSystem.Models;

namespace OnlineElectionSystem.EventManagement.Interfaces
{
    public interface IUserEventHandler
    {
        void OnUserRegistered(User user);
     
    }
}

