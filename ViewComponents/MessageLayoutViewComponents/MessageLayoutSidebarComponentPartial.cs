using IdentityEmail.Context;
using IdentityEmail.Entities;
using IdentityEmail.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityEmail.ViewComponents.MessageLayoutViewComponents
{
    public class MessageLayoutSidebarComponentPartial : ViewComponent
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public MessageLayoutSidebarComponentPartial(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.GetUserAsync(UserClaimsPrincipal);
            if (user == null) return Content("");

            var model = new SidebarViewModel
            {
                Categories = await _context.Categories.ToListAsync(),
                UnreadCount = await _context.Messages.CountAsync(x =>
    x.ReceiverEmail == user.Email && !x.IsDraft && !x.IsDeletedByReceiver && !x.IsRead),
                DraftCount = await _context.Messages.CountAsync(x => (x.SenderEmail == user.Email && x.IsDraft)),
                StarredCount = await _context.Messages.CountAsync(x =>
                    (x.ReceiverEmail == user.Email && x.IsStarredByReceiver && !x.IsDeletedByReceiver)
                 || (x.SenderEmail == user.Email && x.IsStarredBySender && !x.IsDeletedBySender))
            };
            return View(model);
        }
    }
}