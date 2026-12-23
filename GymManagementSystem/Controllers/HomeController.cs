using GymManagementSystem.Models;
using GymManagementSystem.Services.Contracts;
using GymManagementSystem.ViewModels.HomeViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GymManagementSystem.Controllers
{
	[Authorize]
	public class HomeController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly ITrainerService _trainerService;
        private readonly IPlanService _planService;
        private readonly IMembershipService _membershipService;
        private readonly ISessionService _sessionService;

        public HomeController(
            IMemberService memberService,
            ITrainerService trainerService,
            IPlanService planService,
            IMembershipService membershipService,
            ISessionService sessionService)
        {
            _memberService = memberService;
            _trainerService = trainerService;
            _planService = planService;
            _membershipService = membershipService;
            _sessionService = sessionService;
        }

        public async Task<IActionResult> Index()
        {
            var members = await _memberService.GetAllMembersAsync();
            var trainers = await _trainerService.GetAllTrainers();
            var plans = await _planService.GetAllPlansAsync();
            var memberships = await _membershipService.GetAllMembershipsAsync();
            var sessions = await _sessionService.GetAllSessionsAsync();

            var model = new DashboardViewModel
            {
                TotalMembers = members.Count(),
                TotalTrainers = trainers.Count(),
                TotalPlans = plans.Count(),
                ActivePlans = plans.Count(p => p.IsActive),
                ActiveMemberships = memberships.Count(m => m.Status == "Active"),
                UpcomingMemberships = memberships.Count(m => m.Status == "Upcoming"),
                ExpiredMemberships = memberships.Count(m => m.Status == "Expired"),
                UpcomingSessions = sessions.Count(s => s.Status == "Upcoming"),
                OngoingSessions = sessions.Count(s => s.Status == "Ongoing"),
                CompletedSessions = sessions.Count(s => s.Status == "Completed"),
                NextSessions = sessions
                    .Where(s => s.EndDate >= DateTime.Now)
                    .OrderBy(s => s.StartDate)
                    .Take(4)
                    .ToList()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}