using Microsoft.AspNetCore.Mvc;
using OnlineElectionSystem.Models;
using OnlineElectionSystem.DataAccess.Interfaces;
using OnlineElectionSystem.DataAccess.Repositories;
using OnlineElectionSystem.EventManagement.EventHandlers;
using OnlineElectionSystem.EventManagement;
using Microsoft.AspNetCore.Components.Web;
using OnlineElectionSystem.EventManagement.Interfaces;
namespace OnlineElectionSystem.Controllers
{
    public class ElectionController : Controller
    {
        private IElectionRepository _repository;
        private IEventManager _eventManager;
        private readonly IElectionEventHandler _eventHandler;

        public ElectionController(IElectionRepository electionRepository,IEventManager eventManager, IElectionEventHandler eventHandler)
        {
            _repository = electionRepository;
            _eventManager = eventManager;
            _eventHandler = eventHandler;
        }

        [HttpGet]
        public IActionResult ViewCandidates(int electionId)
        {
            var candidates = _repository.GetCandidatesByElectionId(electionId);
            return View(candidates);
        }

        [HttpGet]
        public IActionResult ViewVotes(int electionId)
        {
            var votes = _repository.GetVotesByElectionId(electionId);
            return View(votes);
        }

        [HttpGet]
        public IActionResult ElectionDetails(int electionId)
        {
            var election = _repository.GetElectionById(electionId);
            return View(election);
        }

        [HttpGet]
        public IActionResult CheckElectionStatus(int electionId)
        {
            var status = _repository.CheckElectionStatus(electionId);
            return Content($"Election Status: {status}");
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ScheduleElection()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ScheduleElection(string Name, string StartDate, string EndDate)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(StartDate) || string.IsNullOrWhiteSpace(EndDate))
            {
                ModelState.AddModelError("", "All fields are required.");
                return View();
            }

            if (!DateTime.TryParse(StartDate, out DateTime startDate) || !DateTime.TryParse(EndDate, out DateTime endDate))
            {
                ModelState.AddModelError("", "Invalid date format.");
                return View();
            }

            if (endDate <= startDate)
            {
                ModelState.AddModelError("", "End date must be after the start date.");
                return View();
            }

            try
            {
                Election election = new Election
                {
                    Name = Name,
                    StartDate = startDate,
                    EndDate = endDate,
                    Status = "Scheduled"
                };

                _eventManager.Subscribe("ScheduleElection", new Action<Election>(_eventHandler.ScheduleElection));
                _eventManager.TriggerEvent("ScheduleElection", election);

                TempData["Message"] = "Election scheduled successfully.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while scheduling the election: " + ex.Message);
                return View();
            }
        }
        //[HttpGet]
        //public IActionResult StartElection(int electionId)
        //{
        //    _eventManager.Subscribe("ElectionStart", new Action<int>(_eventHandler.StartElection));
        //    _eventManager.TriggerEvent("ElectionStart", electionId);


        //    return RedirectToAction("GetAllElections");
        //}
        [HttpGet]
        public IActionResult UpdateElectionDetails(int electionId)
        {
            var election = _repository.GetElectionById(electionId);
            return View(election);
        }

        [HttpPost]
        public IActionResult UpdateElectionDetails(int electionId, string name, DateTime startDate, DateTime endDate)
        {
            if (startDate >= endDate)
            {
                return BadRequest("Invalid election data.");
            }

            var election = new Election
            {
                ElectionId = electionId,
                Name = name,
                StartDate = startDate,
                EndDate = endDate,
                Status = "Scheduled"
            };

            _eventManager.Subscribe("ElectionUpdate", new Action<Election>(_eventHandler.UpdateElection));
            _eventManager.TriggerEvent("ElectionUpdate", election);

            return RedirectToAction("ElectionDetails", electionId);
        }
        //[HttpGet]
        //public IActionResult CloseElection(int electionId)
        //{
        //    _repository.CloseElection(electionId);
        //    return RedirectToAction("GetAllElections");
        //}
        public IActionResult GetAllElections()
        {
            var elections = _repository.GetAllElections();
            return View(elections);
        }
    }

}
