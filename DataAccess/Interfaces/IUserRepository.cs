using OnlineElectionSystem.Models;
using System.Collections.Generic;

namespace OnlineElectionSystem.DataAccess.Interfaces
{
    public interface IUserRepository
    {
        void InsertUser(User user);
        void UpdateUser(User user);
        User GetUserById(int userId);
        List<User> GetAllUsers();
        void DeleteUser(int userId);
        bool IsAdmin(string email);
        List<User> GetUsersByRole(string role);
        User GetUserByEmail(string email);
        bool ValidateUser(string email, string password);
        int GetVoterIdByUserId(int userId);


}
}


