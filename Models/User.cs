namespace OnlineElectionSystem.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string CNIC { get; set; }
        public DateTime DOB { get; set; }
        public string Role { get; set; } 
        public bool IsCandidate {  get; set; }
    }
}
