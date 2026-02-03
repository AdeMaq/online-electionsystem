namespace OnlineElectionSystem.Models.ViewModels
{
    public class VoteDetailsViewModel
    {
        public string ElectionName { get; set; }
        public string CandidateName { get; set; }
        public string CandidatePhotoUrl { get; set; }
        public string VoterName { get; set; }
        public string VoterEmail { get; set; }
        public DateTime CastDateTime { get; set; }
    }

}
