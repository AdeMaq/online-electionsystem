using Microsoft.AspNetCore.Mvc;
using OnlineElectionSystem.DataAccess.Interfaces;
using OnlineElectionSystem.EventManagement;
using OnlineElectionSystem.EventManagement.Interfaces;
using OnlineElectionSystem.Models;
using OnlineElectionSystem.Models.ViewModels;

namespace OnlineElectionSystem.Controllers
{

    // VoteController.cs
    public class VoteController : Controller
    {
        private readonly ICandidateRepository _candidateRepository;
        private readonly IVoteRepository _voteRepository;
        private readonly IElectionRepository _electionRepository;
        private readonly IUserRepository _userRepository;
        private readonly IVoteEventHandler _voteEventHandler;
        private IEventManager _eventManager;


        public VoteController(IElectionRepository electionRepository,ICandidateRepository candidateRepository,IVoteRepository voteRepository,IEventManager eventManager, IVoteEventHandler voteEventHandler,IUserRepository userRepository)
        {
            _candidateRepository = candidateRepository;
            _voteRepository = voteRepository;
            _eventManager = eventManager;
            _voteEventHandler = voteEventHandler;
            _electionRepository = electionRepository;
            _userRepository = userRepository;
          
        }
        [HttpGet]
        public IActionResult GetCandidates(int electionId)
        {
            // Fetch the list of candidates from the repository
            var candidates = _electionRepository.GetCandidatesByElectionId(electionId);

            // Return the list as JSON
            return Json(candidates);
        }
        [HttpGet]
        public IActionResult CastVoteForm()
        {
            int? electionId = HttpContext.Session.GetInt32("ElectionId");
            int electionIdValue = 2;// electionId ?? 0;

            if (electionIdValue == 0)
            {
                return RedirectToAction("Index", "Home");
            }
            List<Candidate> candidates = _electionRepository.GetCandidatesByElectionId(electionIdValue);// electionId);

            if (candidates == null)
            {
                return RedirectToAction("Index", "Home");
            }
            // Create a Vote object
            return View(candidates);
        }
        [HttpPost]
        public IActionResult CreateVote(int candidateId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            int? electionId = HttpContext.Session.GetInt32("ElectionId");

            int electionIdValue = electionId ?? 0;
            int userIdValue = userId ?? 0;
            if (electionIdValue == 0 || userIdValue == 0)
            {
                return RedirectToAction("Index", "Home");
            }
            int voterId = _userRepository.GetVoterIdByUserId(userIdValue);  
            if(_electionRepository.IsVoterVotedInThisElection(voterId,electionIdValue))
            {
                ModelState.AddModelError(string.Empty, "You can vote just once!");
                return RedirectToAction("Index", "Home");
            }
            Vote vote = new Vote
            {
                VoterId = voterId, //hard code user and add its id for now
                CandidateId = candidateId,
                ElectionId = electionIdValue,  // You can set this value as needed
                CastDateTime = DateTime.UtcNow // Set the current timestamp
            };


            List<Candidate> candidates = _electionRepository.GetCandidatesByElectionId(electionIdValue);
            if (candidates == null)
            {
                return RedirectToAction("Index", "Home");
            }
            
            if (vote == null)
            {
                return RedirectToAction("Index", "Home");
            }



            _eventManager.Subscribe("VoteCast", new Action<Vote>(_voteEventHandler.OnVoteCast));
            _eventManager.TriggerEvent("VoteCast",vote);



            return RedirectToAction("CastVoteForm", "Vote",candidates);

        }
        [HttpGet]
        public IActionResult GetVoteDetails(int id)
        {
            Vote voteDetails = _voteRepository.GetVoteById(id);
            int? electionId = HttpContext.Session.GetInt32("ElectionId");
            int electionIdValue = electionId ?? 0;
            if (electionIdValue == 0)
            {
                return RedirectToAction("Index", "Home");
            }
            Election election = _electionRepository.GetElectionById(electionIdValue);
            election.Candidates = _electionRepository.GetCandidatesByElectionId(electionIdValue);
            Candidate candidate = _candidateRepository.GetCandidateById(voteDetails.CandidateId);
            //if (candidate == null)
            //{
            //    candidate = new Candidate { Name = "Ahmed" };
            //}
            //Console.WriteLine(candidate.ToString());
            var voterId = _voteRepository.GetVoterIdByVoteId(id);
            var user = _userRepository.GetUserById(voterId);

            VoteDetailsViewModel viewModel = new VoteDetailsViewModel
            {
                ElectionName = election.Name,
                CandidateName = candidate.Name,
                CandidatePhotoUrl = candidate.ProfilePicture,
                VoterName = user.Name,
                VoterEmail = user.Email, //pending when userrepo will made
                CastDateTime = voteDetails.CastDateTime
                //voteDetails.CastDateTime,//DateTime.UtcNow,//voteDetails.CastDateTime,
            };

            return View(viewModel);

        }
        [HttpGet]
        public IActionResult CandidateVotes(int candidateId)
        {
            List<Vote> votes = _voteRepository.GetVotesByCandidate(candidateId);
            return View(votes);
        }
        [HttpGet]
        public IActionResult ElectionVotes(int electionId)
        {
            List<Vote> votes = _voteRepository.GetVotesByElection(electionId);
            return View(votes);
        }

    }



}
