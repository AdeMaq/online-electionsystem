using Microsoft.AspNetCore.Mvc;
using OnlineElectionSystem.DataAccess;
using OnlineElectionSystem.DataAccess.Interfaces;
using OnlineElectionSystem.Models;
using OnlineElectionSystem.EventManagement;
using OnlineElectionSystem.EventManagement.Interfaces;
using System.Collections.Generic;
using OnlineElectionSystem.Models.ViewModels;

namespace OnlineElectionSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly ICandidateRepository _candidateRepository;
        private readonly IUserRepository _userRepository;
        private readonly IEventManager _eventManager;
        private readonly IElectionRepository _electionRepository;
        private readonly IVoteRepository _voteRepository;
        private readonly IAdminEventHandler _adminEventHandler;
        private readonly IElectionEventHandler _electioneventHandler;
      

        public AdminController(ICandidateRepository candidateRepository, IUserRepository userRepository, IEventManager eventManager, IElectionRepository electionRepository, IVoteRepository voteRepository, IAdminEventHandler adminEventHandler,IElectionEventHandler electionEventHandler)
        {
            _candidateRepository = candidateRepository;
            _userRepository = userRepository;
            _eventManager = eventManager;
            _electionRepository = electionRepository;
            _voteRepository = voteRepository;
            _adminEventHandler = adminEventHandler;
            _electioneventHandler = electionEventHandler;
        }
        public IActionResult AcceptCandidate(Candidate candidate)
        {
            //_candidateRepository.InsertCandidate(candidate);
            //_eventManager.Subscribe("AddCandidate", new Action<int>(_adminEventHandler.HandleRegisterForCandidateEvent));
            //_eventManager.TriggerEvent("AddCandidate", candidate.CandidateId);
            return RedirectToAction("Index","Home");
        }
        public IActionResult DeleteCandidate(int candidateId)
        {
            //_candidateRepository.DeleteCandidate(candidateId);
            _eventManager.Subscribe("RemoveCandidate", new Action<int>(_adminEventHandler.HandleWithdrawFromCandidateEvent));
            
            _eventManager.TriggerEvent("RemoveCandidate", candidateId);
            return RedirectToAction("Index","Home");
        }
        public IActionResult GetVoterList()
        {
            List<User> voters = _userRepository.GetUsersByRole("Voter");
            return View(voters);
        }
        public bool IsAdmin(string email)
        {
            return _userRepository.IsAdmin(email);
        }
       
        public IActionResult StartElection(int electionId)
        {
            HttpContext.Session.SetInt32("ElectionId", electionId);
            _eventManager.Subscribe("ElectionStart", new Action<int>(_electioneventHandler.StartElection));
            _eventManager.TriggerEvent("ElectionStart", electionId);
            
            Console.WriteLine($"Election with ID {electionId} has started.");
            return RedirectToAction("Index","Home");
        }
        public IActionResult EndElection(int electionId)
        {
           if( HttpContext.Session.Keys.Contains("ElectionId"))
            {
                HttpContext.Session.Remove("ElectionId");
            }
            _eventManager.Subscribe("ElectionEnd", new Action<int>(_electioneventHandler.EndElection));
            _eventManager.TriggerEvent("ElectionEnd", electionId);

            Console.WriteLine($"Election with ID {electionId} has ended.");
            return RedirectToAction("Index","Home");
        }
        //[HttpPost]
        //public IActionResult UpdateElection(Election election)
        //{
        //    if (election == null || election.StartDate >= election.EndDate)
        //    {
        //        return BadRequest("Invalid election data.");
        //    }
           
        //    var existingElection = _electionRepository.GetElectionById(election.ElectionId);
        //    if (existingElection == null)
        //    {
        //        return NotFound("Election not found.");
        //    }
        //    _eventManager.Subscribe("ElectionUpdate", new Action<Election>(_electioneventHandler.UpdateElection));
        //    _eventManager.TriggerEvent("ElectionUpdate", election);

        //    return Ok("Election updated and event triggered successfully.");
        //}
        [HttpGet]
        public IActionResult ElectionResult(int electionId)
        {
            // Fetch the election details
            var election = _electionRepository.GetElectionById(electionId);
            election.Candidates = _electionRepository.GetCandidatesByElectionId(electionId);
            if (election == null)
            {
                return NotFound("Election not found.");
            }

            // Fetch all votes for this election
            var votes = _voteRepository.GetVotesByElection(electionId);

            // Calculate total votes
            var totalVotes = votes.Count();

            // Determine the winner (candidate with the highest votes)
          
            var winner = election.Candidates
                .OrderByDescending(candidate => votes.Count(vote => vote.CandidateId == candidate.CandidateId))
                .FirstOrDefault();
            if (DateTime.UtcNow < election.EndDate)
            {
                winner = null;
            }

            // Calculate voter turnout percentage
            var totalVoters = _userRepository.GetUsersByRole("Voter").Count;
            var turnoutPercentage = totalVoters > 0 ? (totalVotes / (double)totalVoters) * 100 : 0;

            // Create the ResultViewModel
            var resultViewModel = new ResultViewModel
            {
                ElectionDetails = election,
                Winner = winner,
                TotalVotes = totalVotes,
                TurnoutPercentage = turnoutPercentage
            };
            return View(resultViewModel);
        }
        //[HttpPost]
        //public IActionResult CreateElection(Election election)
        //{
        //    if (election == null || election.StartDate >= election.EndDate)
        //    {
        //        return BadRequest("Invalid election data.");
        //    }
        //    _electionRepository.InsertElection(election);
        //    _eventManager.TriggerCreateElectionEvent(election);

        //    return Ok("Election created and event triggered successfully.");
        //}
        //[HttpPost]
        //public IActionResult DeleteElection(int electionId)
        //{
        //    var existingElection = _electionRepository.GetElectionById(electionId);
        //    if (existingElection == null)
        //    {
        //        return NotFound("Election not found.");
        //    }
        //    _electionRepository.DeleteElection(electionId);
        //    _eventManager.TriggerDeleteElectionEvent(electionId);

        //    return Ok("Election deleted and event triggered successfully.");
        //}
    }
}
