using OnlineElectionSystem.DataAccess.Interfaces;
using OnlineElectionSystem.EventManagement.Interfaces;
using OnlineElectionSystem.Models;
using System;

namespace OnlineElectionSystem.EventManagement.EventHandlers
{
    public class UserEventHandler : IUserEventHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IVoteRepository _voteRepository;
        public UserEventHandler(IUserRepository userRepository, IVoteRepository voteRepository)
        {
            _userRepository = userRepository;
            _voteRepository = voteRepository;
        }

        public void OnUserRegistered(User user)
        {
            _userRepository.InsertUser(user);
            int id = _userRepository.GetUserByEmail(user.Email).UserId;
            if(_voteRepository.InsertUserAsAVoter(id))
            {
                Console.WriteLine($"User Registered: {user.Name} ({user.Email})");
            }
         

        }


        private void SendWelcomeEmail(User user)
        {
            // Simulate sending a welcome email
            Console.WriteLine($"Welcome email sent to {user.Email}.");
        }
    }
}

