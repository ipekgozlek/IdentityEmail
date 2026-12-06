using Microsoft.AspNetCore.Authorization;
using IdentityEmail.Context;
using IdentityEmail.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityEmail.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public MessageController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Inbox()
        {
            var value = await _userManager.GetUserAsync(User);
            var messageInboxList = await _context.Messages.Where(x => x.ReceiverEmail == value.Email && !x.IsDraft && !x.IsDeletedByReceiver).OrderByDescending(x => x.SendDate).ToListAsync();
            return View(messageInboxList);
        }
        public async Task<IActionResult> Sendbox()
        {
            var value = await _userManager.GetUserAsync(User);
            var messageList = await _context.Messages.Where(x => x.SenderEmail == value.Email && !x.IsDraft && !x.IsDeletedBySender).OrderByDescending(x => x.SendDate).ToListAsync();
            return View(messageList);
        }
        public IActionResult CreateMessage()
        {

            return View();
        }

        [HttpPost]

        public async Task<IActionResult> CreateMessage(Message message)
        {
            var values = await _userManager.GetUserAsync(User);

            message.SendDate = DateTime.Now;
            message.SenderEmail = values.Email;
            message.IsRead = false;
           

            _context.Messages.Add(message);

           await _context.SaveChangesAsync();
            return RedirectToAction("Sendbox");
        }

        public async Task<IActionResult> MessageDetail(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            var message = await _context.Messages.FirstOrDefaultAsync(x =>
                x.MessageId == id && (x.ReceiverEmail == user.Email || x.SenderEmail == user.Email));

            if (message == null) return NotFound();

            if (message.ReceiverEmail == user.Email && !message.IsRead)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }

            ViewBag.IsReceiver = message.ReceiverEmail == user.Email;
            return View(message);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsUnread(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            var message = await _context.Messages.FirstOrDefaultAsync(x =>
                x.MessageId == id && x.ReceiverEmail == user.Email);         

            if (message == null) return NotFound();

            message.IsRead = false;
            await _context.SaveChangesAsync();          

            return RedirectToAction("Inbox");      
        } 
    }
}
