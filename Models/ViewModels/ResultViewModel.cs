namespace OnlineElectionSystem.Models.ViewModels
{
    public class ResultViewModel
    {
        public Election ElectionDetails { get; set; }
        public Candidate Winner {  get; set; }
        public int TotalVotes {  get; set; }
        public double TurnoutPercentage { get; set; }
    }
}
