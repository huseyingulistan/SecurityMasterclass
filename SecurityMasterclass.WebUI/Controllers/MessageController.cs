using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.EntityLayer.Concrete;
using SecurityMasterclass.WebUI.Hubs;
using SecurityMasterclass.WebUI.Models;

namespace SecurityMasterclass.WebUI.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly Context _context;
        private readonly IHubContext<MessageHub> _hubContext;

        public MessageController(
            UserManager<AppUser> userManager,
            Context context,
            IHubContext<MessageHub> hubContext)
        {
            _userManager = userManager;
            _context = context;
            _hubContext = hubContext;
        }

        // =========================
        // YENİ MESAJ
        // =========================

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMessageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var sender = await _userManager.GetUserAsync(User);

            if (sender == null)
            {
                return Unauthorized();
            }

            var receiver =
                await _userManager.FindByNameAsync(model.ReceiverUserName);

            if (receiver == null)
            {
                ModelState.AddModelError(
                    "ReceiverUserName",
                    "Alıcı kullanıcı bulunamadı."
                );

                return View(model);
            }

            // Kullanıcı kendisine mesaj gönderemez
            if (receiver.Id == sender.Id)
            {
                ModelState.AddModelError(
                    "ReceiverUserName",
                    "Kendinize mesaj gönderemezsiniz."
                );

                return View(model);
            }

            var message = new Message
            {
                SenderId = sender.Id,
                ReceiverId = receiver.Id,
                Subject = model.Subject,
                Content = model.Content,
                SentDate = DateTime.Now,
                IsRead = false
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            var auditLog = new AuditLog
            {
                UserId = sender.Id,
                UserName = sender.UserName!,
                Action = "SendMessage",
                ControllerName = "Message",
                IpAddress =
                    HttpContext.Connection.RemoteIpAddress?.ToString()
                    ?? "Unknown",
                CreatedDate = DateTime.Now,
                IsSuccess = true,
                Description =
                    $"Mesaj ID {message.MessageId}, {receiver.UserName} kullanıcısına gönderildi."
            };

            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            await _hubContext.Clients
                .User(receiver.Id)
                .SendAsync(
                    "ReceiveMessageNotification",
                    sender.UserName,
                    message.Subject,
                    message.MessageId
                );

            TempData["SuccessMessage"] =
                "Mesaj başarıyla gönderildi.";

            return RedirectToAction("Outbox");
        }



        // =========================
        // GELEN KUTUSU
        // =========================

        [HttpGet]
        public async Task<IActionResult> Inbox(
            string? search,
            string? filter)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);

            var messages = (
                from message in _context.Messages
                join sender in _context.Users
                    on message.SenderId equals sender.Id

                where message.ReceiverId == currentUser!.Id
                      && !message.IsDeletedByReceiver

                      && (string.IsNullOrWhiteSpace(search)
                          || message.Subject.Contains(search)
                          || sender.UserName!.Contains(search))

                      && (string.IsNullOrWhiteSpace(filter)
                          || filter == "all"
                          || (filter == "unread" && !message.IsRead)
                          || (filter == "read" && message.IsRead)
                          || (filter == "starred" &&
                              message.IsStarredByReceiver))

                orderby message.SentDate descending

                select new InboxMessageViewModel
                {
                    MessageId = message.MessageId,
                    SenderUserName = sender.UserName!,
                    Subject = message.Subject,
                    SentDate = message.SentDate,
                    IsRead = message.IsRead,
                    IsStarred = message.IsStarredByReceiver
                }
            ).ToList();

            return View(messages);
        }

        // =========================
        // GELEN MESAJ DETAYI
        // =========================

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);

            var message = await _context.Messages
                .FirstOrDefaultAsync(x =>
                    x.MessageId == id &&
                    x.ReceiverId == currentUser!.Id);

            if (message == null)
            {
                return NotFound();
            }

            if (!message.IsRead)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }

            var sender =
                await _userManager.FindByIdAsync(message.SenderId);

            var model = new MessageDetailViewModel
            {
                MessageId = message.MessageId,
                SenderUserName = sender!.UserName!,
                Subject = message.Subject,
                Content = message.Content,
                SentDate = message.SentDate,
                IsRead = message.IsRead
            };

            return View(model);
        }

        // =========================
        // GİDEN KUTUSU
        // =========================

        [HttpGet]
        public async Task<IActionResult> Outbox()
        {
            var currentUser =
                await _userManager.GetUserAsync(User);

            var messages = (
                from message in _context.Messages
                join receiver in _context.Users
                    on message.ReceiverId equals receiver.Id

                where message.SenderId == currentUser!.Id
                      && !message.IsDeletedBySender

                orderby message.SentDate descending

                select new OutboxMessageViewModel
                {
                    MessageId = message.MessageId,
                    ReceiverUserName = receiver.UserName!,
                    Subject = message.Subject,
                    SentDate = message.SentDate,
                    IsRead = message.IsRead,
                    IsStarred = message.IsStarredBySender
                }
            ).ToList();

            return View(messages);
        }

        // =========================
        // GİDEN MESAJ DETAYI
        // =========================

        [HttpGet]
        public async Task<IActionResult> OutboxDetail(int id)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);

            var message = await _context.Messages
                .FirstOrDefaultAsync(x =>
                    x.MessageId == id &&
                    x.SenderId == currentUser!.Id);

            if (message == null)
            {
                return NotFound();
            }

            return View(message);
        }

        // =========================
        // YANITLA - GET
        // =========================

        [HttpGet]
        public async Task<IActionResult> Reply(int id)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);

            var message = await _context.Messages
                .FirstOrDefaultAsync(x =>
                    x.MessageId == id &&
                    x.ReceiverId == currentUser!.Id);

            if (message == null)
            {
                return NotFound();
            }

            var sender =
                await _userManager.FindByIdAsync(message.SenderId);

            var model = new ReplyMessageViewModel
            {
                ReceiverUserName = sender!.UserName!,
                Subject = $"Re: {message.Subject}"
            };

            return View(model);
        }

        // =========================
        // YANITLA - POST
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reply(ReplyMessageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var sender =
                await _userManager.GetUserAsync(User);

            if (sender == null)
            {
                return Unauthorized();
            }

            var receiver =
                await _userManager.FindByNameAsync(
                    model.ReceiverUserName);

            if (receiver == null)
            {
                ModelState.AddModelError(
                    "",
                    "Alıcı kullanıcı bulunamadı."
                );

                return View(model);
            }

            var message = new Message
            {
                SenderId = sender.Id,
                ReceiverId = receiver.Id,
                Subject = model.Subject,
                Content = model.Content,
                SentDate = DateTime.Now,
                IsRead = false
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            var auditLog = new AuditLog
            {
                UserId = sender.Id,
                UserName = sender.UserName!,
                Action = "ReplyMessage",
                ControllerName = "Message",
                IpAddress =
                    HttpContext.Connection.RemoteIpAddress?.ToString()
                    ?? "Unknown",
                CreatedDate = DateTime.Now,
                IsSuccess = true,
                Description =
                    $"Mesaj ID {message.MessageId}, {receiver.UserName} kullanıcısına yanıt olarak gönderildi."
            };

            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            await _hubContext.Clients
                .User(receiver.Id)
                .SendAsync(
                    "ReceiveMessageNotification",
                    sender.UserName,
                    message.Subject,
                    message.MessageId
                );

            TempData["SuccessMessage"] =
                "Yanıt başarıyla gönderildi.";

            return RedirectToAction("Inbox");
        }

        // =========================
        // GELEN KUTUSUNDAN SİL
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFromInbox(int id)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);

            var message = await _context.Messages
                .FirstOrDefaultAsync(x =>
                    x.MessageId == id &&
                    x.ReceiverId == currentUser!.Id);

            if (message == null)
            {
                return NotFound();
            }

            message.IsDeletedByReceiver = true;

            var auditLog = new AuditLog
            {
                UserId = currentUser.Id,
                UserName = currentUser.UserName!,
                Action = "DeleteMessage",
                ControllerName = "Message",
                IpAddress =
                    HttpContext.Connection.RemoteIpAddress?.ToString()
                    ?? "Unknown",
                CreatedDate = DateTime.Now,
                IsSuccess = true,
                Description =
                    $"Mesaj ID {message.MessageId} gelen kutusundan silindi."
            };

            _context.AuditLogs.Add(auditLog);

            await _context.SaveChangesAsync();

            return RedirectToAction("Inbox");
        }
        // =========================
        // GİDEN KUTUSUNDAN SİL
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFromOutbox(int id)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);

            var message = await _context.Messages
                .FirstOrDefaultAsync(x =>
                    x.MessageId == id &&
                    x.SenderId == currentUser!.Id);

            if (message == null)
            {
                return NotFound();
            }

            message.IsDeletedBySender = true;

            var auditLog = new AuditLog
            {
                UserId = currentUser.Id,
                UserName = currentUser.UserName!,
                Action = "DeleteMessage",
                ControllerName = "Message",
                IpAddress =
                    HttpContext.Connection.RemoteIpAddress?.ToString()
                    ?? "Unknown",
                CreatedDate = DateTime.Now,
                IsSuccess = true,
                Description =
                    $"Mesaj ID {message.MessageId} giden kutusundan silindi."
            };

            _context.AuditLogs.Add(auditLog);

            await _context.SaveChangesAsync();

            return RedirectToAction("Outbox");
        }

        // =========================
        // GELEN MESAJ YILDIZ
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStarInbox(int id)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);

            if (currentUser == null)
            {
                return Unauthorized();
            }

            var message = await _context.Messages
                .FirstOrDefaultAsync(x =>
                    x.MessageId == id &&
                    x.ReceiverId == currentUser.Id);

            if (message == null)
            {
                return NotFound();
            }

            message.IsStarredByReceiver =
                !message.IsStarredByReceiver;

            var auditLog = new AuditLog
            {
                UserId = currentUser.Id,
                UserName = currentUser.UserName!,
                Action = message.IsStarredByReceiver
                    ? "StarMessage"
                    : "UnstarMessage",

                ControllerName = "Message",

                IpAddress =
                    HttpContext.Connection.RemoteIpAddress?.ToString()
                    ?? "Unknown",

                CreatedDate = DateTime.Now,
                IsSuccess = true,

                Description = message.IsStarredByReceiver
                    ? $"Mesaj ID {message.MessageId} gelen kutusunda yıldızlandı."
                    : $"Mesaj ID {message.MessageId} gelen kutusunda yıldızdan çıkarıldı."
            };

            _context.AuditLogs.Add(auditLog);

            await _context.SaveChangesAsync();

            return RedirectToAction("Inbox");
        }

        // =========================
        // GİDEN MESAJ YILDIZ
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStarOutbox(int id)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);

            if (currentUser == null)
            {
                return Unauthorized();
            }

            var message = await _context.Messages
                .FirstOrDefaultAsync(x =>
                    x.MessageId == id &&
                    x.SenderId == currentUser.Id);

            if (message == null)
            {
                return NotFound();
            }

            message.IsStarredBySender =
                !message.IsStarredBySender;

            var auditLog = new AuditLog
            {
                UserId = currentUser.Id,
                UserName = currentUser.UserName!,
                Action = message.IsStarredBySender
                    ? "StarMessage"
                    : "UnstarMessage",

                ControllerName = "Message",

                IpAddress =
                    HttpContext.Connection.RemoteIpAddress?.ToString()
                    ?? "Unknown",

                CreatedDate = DateTime.Now,
                IsSuccess = true,

                Description = message.IsStarredBySender
                    ? $"Mesaj ID {message.MessageId} giden kutusunda yıldızlandı."
                    : $"Mesaj ID {message.MessageId} giden kutusunda yıldızdan çıkarıldı."
            };

            _context.AuditLogs.Add(auditLog);

            await _context.SaveChangesAsync();

            return RedirectToAction("Outbox");
        }

        // =========================
        // YILDIZLI MESAJLAR
        // =========================

        [HttpGet]
        public async Task<IActionResult> Starred()
        {
            var currentUser =
                await _userManager.GetUserAsync(User);

            var receivedMessages =
                from message in _context.Messages
                join sender in _context.Users
                    on message.SenderId equals sender.Id

                where message.ReceiverId == currentUser!.Id
                      && message.IsStarredByReceiver
                      && !message.IsDeletedByReceiver

                select new StarredMessageViewModel
                {
                    MessageId = message.MessageId,
                    OtherUserName = sender.UserName!,
                    Subject = message.Subject,
                    SentDate = message.SentDate,
                    IsRead = message.IsRead,
                    MessageType = "Gelen"
                };

            var sentMessages =
                from message in _context.Messages
                join receiver in _context.Users
                    on message.ReceiverId equals receiver.Id

                where message.SenderId == currentUser!.Id
                      && message.IsStarredBySender
                      && !message.IsDeletedBySender

                select new StarredMessageViewModel
                {
                    MessageId = message.MessageId,
                    OtherUserName = receiver.UserName!,
                    Subject = message.Subject,
                    SentDate = message.SentDate,
                    IsRead = message.IsRead,
                    MessageType = "Giden"
                };

            var messages = receivedMessages
                .Concat(sentMessages)
                .OrderByDescending(x => x.SentDate)
                .ToList();

            return View(messages);
        }
    }
}