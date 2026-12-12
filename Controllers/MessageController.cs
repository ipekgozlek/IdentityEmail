using Microsoft.AspNetCore.Authorization;
using IdentityEmail.Context;
using IdentityEmail.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IdentityEmail.Models;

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

        public async Task<IActionResult> Inbox(string? search)
        {
            var value = await _userManager.GetUserAsync(User);
            var query = _context.Messages
                .Include(x => x.ReceiverCategory)
                .Where(x => x.ReceiverEmail == value.Email && !x.IsDraft && !x.IsDeletedByReceiver);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x => x.Subject.Contains(search)
                                      || x.MessageDetail.Contains(search)
                                      || x.SenderEmail.Contains(search));
            }

            var messageInboxList = await query.OrderByDescending(x => x.SendDate).ToListAsync();

            ViewBag.Search = search;
            var senderEmails = messageInboxList.Select(x => x.SenderEmail).Distinct().ToList();

            ViewBag.SenderNames = await _userManager.Users
                .Where(u => senderEmails.Contains(u.Email))
                .ToDictionaryAsync(u => u.Email!, u => u.Name + " " + u.Surname);

            return View(messageInboxList);
        }
        public async Task<IActionResult> Sendbox(string? search)
        {
            var value = await _userManager.GetUserAsync(User);
            var query = _context.Messages
                .Where(x => x.SenderEmail == value.Email && !x.IsDraft && !x.IsDeletedBySender);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x => x.Subject.Contains(search)
                                      || x.MessageDetail.Contains(search)
                                      || x.ReceiverEmail.Contains(search));
            }

            var messageList = await query.OrderByDescending(x => x.SendDate).ToListAsync();

            ViewBag.Search = search;
            var receiverEmails = messageList.Select(x => x.ReceiverEmail).Distinct().ToList();

            ViewBag.ReceiverNames = await _userManager.Users
                .Where(u => receiverEmails.Contains(u.Email))
                .ToDictionaryAsync(u => u.Email!, u => u.Name + " " + u.Surname);

            return View(messageList);
        }
        public IActionResult CreateMessage()
        { 

            return View();
        }

        [HttpPost]

        public async Task<IActionResult> CreateMessage(CreateMessageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var receiver = await _userManager.FindByEmailAsync(model.ReceiverEmail);
            if (receiver == null)
            {
                ModelState.AddModelError(nameof(model.ReceiverEmail), "Bu e-posta adresine kayıtlı bir kullanıcı yok.");
                return View(model);
            }
            var sender = await _userManager.GetUserAsync(User);

            Message? message;
            if (model.DraftId.HasValue)
            {
                message = await _context.Messages.FirstOrDefaultAsync(x =>
                    x.MessageId == model.DraftId && x.SenderEmail == sender.Email && x.IsDraft);
                if (message == null) return NotFound();
                message.IsDraft = false;
            }
            else
            {
                message = new Message();
                _context.Messages.Add(message);
            }

            message.SenderEmail = sender.Email;
            message.ReceiverEmail = receiver.Email;
            message.Subject = model.Subject;
            message.MessageDetail = model.MessageDetail;
            message.SendDate = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Mesajınız gönderildi.";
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
            ViewBag.IsStarred = ViewBag.IsReceiver ? message.IsStarredByReceiver : message.IsStarredBySender;
            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.CategoryId = ViewBag.IsReceiver ? message.ReceiverCategoryId : message.SenderCategoryId;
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

        public async Task<IActionResult> Reply(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var original = await _context.Messages.FirstOrDefaultAsync(x => x.MessageId == id && x.ReceiverEmail == user.Email);

            if (original == null) return NotFound();

            var model = new CreateMessageViewModel
            {
                ReceiverEmail = original.SenderEmail,
                Subject = "Re: " + original.Subject,
                MessageDetail = $"\n\n--- Orijinal Mesaj ---\nGönderen: {original.SenderEmail}\nTarih: {original.SendDate}\nKonu: {original.Subject}\n\n{original.MessageDetail}"
            };
            return View("CreateMessage", model);
        }
        public async Task<IActionResult> Forward(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var original = await _context.Messages.FirstOrDefaultAsync(x => x.MessageId == id && (x.ReceiverEmail == user.Email || x.SenderEmail == user.Email));

            if (original == null) return NotFound();

            var model = new CreateMessageViewModel
            {
                ReceiverEmail = "",
                Subject = "Fwd: " + original.Subject,
                MessageDetail = $"\n\n--- Orijinal Mesaj ---\nGönderen: {original.SenderEmail}\nTarih: {original.SendDate}\nKonu: {original.Subject}\n\n{original.MessageDetail}"
            };
            return View("CreateMessage", model);
        }
        [HttpPost]
        public async Task<IActionResult> ToggleStar(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var message = await _context.Messages.FirstOrDefaultAsync(x =>
                x.MessageId == id && (x.ReceiverEmail == user.Email || x.SenderEmail == user.Email));
            if (message == null) return NotFound();

            if (message.ReceiverEmail == user.Email)
                message.IsStarredByReceiver = !message.IsStarredByReceiver;
            else
                message.IsStarredBySender = !message.IsStarredBySender;

            await _context.SaveChangesAsync();
            return RedirectToAction("MessageDetail", new { id });
        }
        public async Task<IActionResult> Starred()
        {
            var user = await _userManager.GetUserAsync(User);
            var list = await _context.Messages
                .Where(x =>
                    (x.ReceiverEmail == user.Email && x.IsStarredByReceiver && !x.IsDeletedByReceiver)
                 || (x.SenderEmail == user.Email && x.IsStarredBySender && !x.IsDeletedBySender))
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();
            return View(list);
        }
        [HttpPost]
        public async Task<IActionResult> MoveToTrash(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var message = await _context.Messages.FirstOrDefaultAsync(x =>
                x.MessageId == id && (x.ReceiverEmail == user.Email || x.SenderEmail == user.Email));
            if (message == null) return NotFound();

            if (message.ReceiverEmail == user.Email)
                message.IsDeletedByReceiver = true;
            else
                message.IsDeletedBySender = true;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Mesaj çöp kutusuna taşındı.";
            return RedirectToAction("Inbox");

        }

        public async Task<IActionResult> Trash()
        {
            var user = await _userManager.GetUserAsync(User);
            var list = await _context.Messages
                .Where(x =>
                    (x.ReceiverEmail == user.Email && x.IsDeletedByReceiver && !x.IsPermanentlyDeletedByReceiver)
                 || (x.SenderEmail == user.Email && x.IsDeletedBySender && !x.IsPermanentlyDeletedBySender))
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();
            return View(list);
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var message = await _context.Messages.FirstOrDefaultAsync(x =>
                x.MessageId == id && (x.ReceiverEmail == user.Email || x.SenderEmail == user.Email));
            if (message == null) return NotFound();

            if (message.ReceiverEmail == user.Email)
                message.IsDeletedByReceiver = false;
            else
                message.IsDeletedBySender = false;

            await _context.SaveChangesAsync();
            TempData["Success"] = "Mesaj geri yüklendi.";
            return RedirectToAction("Trash");
        }

        [HttpPost]
        public async Task<IActionResult> DeletePermanently(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var message = await _context.Messages.FirstOrDefaultAsync(x =>
     x.MessageId == id &&
     ((x.ReceiverEmail == user.Email && x.IsDeletedByReceiver && !x.IsPermanentlyDeletedByReceiver)
      || (x.SenderEmail == user.Email && x.IsDeletedBySender && !x.IsPermanentlyDeletedBySender)));
            if (message == null) return NotFound();
            if (message.ReceiverEmail == user.Email)
                message.IsPermanentlyDeletedByReceiver = true;
            else
                message.IsPermanentlyDeletedBySender = true;
            if (message.IsPermanentlyDeletedByReceiver && message.IsPermanentlyDeletedBySender)
            {
                _context.Messages.Remove(message);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Mesaj kalıcı olarak silindi.";
            return RedirectToAction("Trash");
        }
        [HttpPost]
        public async Task<IActionResult> SaveDraft(CreateMessageViewModel model)
        {

            var user = await _userManager.GetUserAsync(User);

            Message? draft;
            if (model.DraftId.HasValue) 
            {
                draft = await _context.Messages.FirstOrDefaultAsync(x =>
                    x.MessageId == model.DraftId && x.SenderEmail == user.Email && x.IsDraft);
                if (draft == null) return NotFound();
            }
            else        
            {
                draft = new Message { SenderEmail = user.Email, IsDraft = true };
                _context.Messages.Add(draft);
            }

            draft.ReceiverEmail = model.ReceiverEmail;
            draft.Subject = model.Subject;
            draft.MessageDetail = model.MessageDetail;
            draft.SendDate = DateTime.Now;

            await _context.SaveChangesAsync();
            TempData["Success"] = "Taslak kaydedildi.";
            return RedirectToAction("Drafts");
        }
        public async Task<IActionResult> Drafts()
        {
            var user = await _userManager.GetUserAsync(User);
            var list = await _context.Messages
                .Where(x => (x.SenderEmail == user.Email && x.IsDraft))
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();
            return View(list);

        }
        public async Task<IActionResult> EditDraft(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var original = await _context.Messages.FirstOrDefaultAsync(x => x.MessageId == id && x.SenderEmail == user.Email && x.IsDraft);

            if (original == null) return NotFound();

            var model = new CreateMessageViewModel
            {
                DraftId = original.MessageId,
                ReceiverEmail = original.ReceiverEmail,
                Subject = original.Subject,
                MessageDetail = original.MessageDetail
            };
            return View("CreateMessage", model);

        }
        [HttpPost]
        public async Task<IActionResult> DeleteDraft(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var draft = await _context.Messages.FirstOrDefaultAsync(x =>
                x.MessageId == id && x.SenderEmail == user.Email && x.IsDraft);
            if (draft == null) return NotFound();

            _context.Messages.Remove(draft);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Taslak silindi.";
            return RedirectToAction("Drafts");
        }
        [HttpPost]
        public async Task<IActionResult> SetCategory(int id, int? categoryId)
        {
            var user = await _userManager.GetUserAsync(User);


            var message = await _context.Messages.FirstOrDefaultAsync(x => x.MessageId == id &&
    (x.ReceiverEmail == user.Email || x.SenderEmail == user.Email));
            if (message == null) return NotFound();

            if (categoryId.HasValue && !await _context.Categories.AnyAsync(x => x.CategoryId == categoryId))
                return BadRequest();


            if (message.ReceiverEmail == user.Email) message.ReceiverCategoryId = categoryId;
            else message.SenderCategoryId = categoryId;

            await _context.SaveChangesAsync();
            TempData["Success"] = "Etiket güncellendi.";
            return RedirectToAction("MessageDetail", new { id });
        }
        public async Task<IActionResult> Tag(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            var messages = await _context.Messages
                .Where(x => !x.IsDraft && (
                    (x.ReceiverEmail == user.Email && x.ReceiverCategoryId == id && !x.IsDeletedByReceiver) ||
                    (x.SenderEmail == user.Email && x.SenderCategoryId == id && !x.IsDeletedBySender)))
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();

            ViewBag.CategoryName = category.CategoryName;
            return View(messages);
        }
    }
}
