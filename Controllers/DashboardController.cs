using IdentityEmail.Context;
using IdentityEmail.Entities;
using IdentityEmail.Extensions;
using IdentityEmail.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace IdentityEmail.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public DashboardController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            var model = new DashboardViewModel
            {
                InboxCount = await _context.Messages.InboxOf(user.Email).CountAsync(),
                SentCount = await _context.Messages.SentOf(user.Email).CountAsync(),
                UnreadCount = await _context.Messages.UnreadOf(user.Email).CountAsync(),
                StarredCount = await _context.Messages.StarredOf(user.Email).CountAsync(),
                DraftCount = await _context.Messages.DraftsOf(user.Email).CountAsync(),
                TrashCount = await _context.Messages.TrashOf(user.Email).CountAsync()
            };

            var startDate = DateTime.Today.AddDays(-6);

            var receivedDates = await _context.Messages
                .Where(x => x.ReceiverEmail == user.Email && !x.IsDraft && x.SendDate >= startDate)
                .Select(x => x.SendDate)
                .ToListAsync();

            var sentDates = await _context.Messages
                .Where(x => x.SenderEmail == user.Email && !x.IsDraft && x.SendDate >= startDate)
                .Select(x => x.SendDate)
                .ToListAsync();

            var tr = new CultureInfo("tr-TR");
            for (int i = 0; i < 7; i++)
            {
                var day = startDate.AddDays(i);
                model.ChartLabels.Add(day.ToString("dd MMM", tr));
                model.ChartReceived.Add(receivedDates.Count(d => d.Date == day));
                model.ChartSent.Add(sentDates.Count(d => d.Date == day));
            }

            return View(model);
        }
    }
}