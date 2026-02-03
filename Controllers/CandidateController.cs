using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using OnlineElectionSystem.DataAccess;
using OnlineElectionSystem.DataAccess.Interfaces;
using OnlineElectionSystem.EventManagement;
using OnlineElectionSystem.EventManagement.Interfaces;
using OnlineElectionSystem.Models;
using System.Reflection;

namespace OnlineElectionSystem.Controllers
{ 
    public class CandidateController : Controller
    {
        //private readonly CandidateRepository _candidateRepository;
        private readonly IEventManager _eventManager;
        private readonly IAdminEventHandler _adminEventHandler;

        public CandidateController( IEventManager eventManager, IAdminEventHandler adminEventHandler)
        {
           // _candidateRepository = candidateRepository;
            _eventManager = eventManager;
            _adminEventHandler = adminEventHandler;
           
        }
        [HttpGet]
        public IActionResult AddCandidate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddCandidate(string name,int age, string cnic, string edu, string party, IFormFile logo, IFormFile profile, string manifesto)
        {
           

            int? electionId = HttpContext.Session.GetInt32("ElectionId");
            int electionIdValue = electionId ?? 0;
            Candidate candidate = new Candidate { Name = name, Age = age, CNIC = cnic, Party = party, Education = edu, Manifesto = manifesto ,ElectionId = 2, VoteCount=0};
            if (profile != null && profile.Length > 0 && logo != null && logo.Length > 0)
            {
                try
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(profile.FileName);
                    var fileName1 = Guid.NewGuid().ToString() + Path.GetExtension(logo.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);
                    var filePath1 = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName1);

                    var imagesDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                    if (!Directory.Exists(imagesDirectory))
                    {
                        Directory.CreateDirectory(imagesDirectory);
                    }

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await profile.CopyToAsync(stream);
                       
                    }
                    using (var stream = new FileStream(filePath1, FileMode.Create))
                    {
                        await logo.CopyToAsync(stream);

                    }

                    candidate.ProfilePicture = "/images/" + fileName;
                    candidate.Logo = "/images/" + fileName1;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error uploading the profile picture: " + ex.Message);
                    return View();
                }
            }
            _eventManager.Subscribe("AddCandidate", new Action<Candidate>(_adminEventHandler.HandleRegisterForCandidateEvent));
            _eventManager.TriggerEvent("AddCandidate", candidate);

            return RedirectToAction("Index","Home");
        }

    }

}
