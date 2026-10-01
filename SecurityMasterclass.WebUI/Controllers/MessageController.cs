using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.EntityLayer.Concrete;
using SecurityMasterclass.WebUI.Hubs;
using SecurityMasterclass.WebUI.Models;
using SecurityMasterclass.WebUI.Services;

namespace SecurityMasterclass.WebUI.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly Context _context;
        private readonly IHubContext<MessageHub> _hubContext;
        private readonly INotificationSettingsService _notificationSettingsService;

        public MessageController(
    UserManager<AppUser> userManager,
    Context context,
    IHubContext<MessageHub> hubContext,
    INotificationSettingsService notificationSettingsService)
        {
            _userManager = userManager;
            _context = context;
            _hubContext = hubContext;
            _notificationSettingsService =
                notificationSettingsService;
        }


        // =========================================================
        // CURRENT TENANT USER
        // =========================================================

        private async Task<AppUser?> GetCurrentTenantUserAsync()
        {
            var user =
                await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return null;
            }

            if (!user.IsActive)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(user.CompanyId))
            {
                return null;
            }

            return user;
        }


        // =========================================================
        // YENİ MESAJ - GET
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var currentUser =
                await GetCurrentTenantUserAsync();

            if (currentUser == null)
            {
                return Forbid();
            }

            return View();
        }


        // =========================================================
        // YENİ MESAJ - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
     CreateMessageViewModel model)
        {
            var sender =
                await GetCurrentTenantUserAsync();

            if (sender == null)
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }


            var receiver =
                await _userManager.FindByNameAsync(
                    model.ReceiverUserName
                );


            // Alıcı:
            // - mevcut olmalı
            // - aynı tenant'a ait olmalı
            // - aktif olmalı
            if (receiver == null ||
                receiver.CompanyId != sender.CompanyId ||
                !receiver.IsActive)
            {
                ModelState.AddModelError(
                    nameof(model.ReceiverUserName),
                    "Alıcı kullanıcı bulunamadı veya firmanıza ait değil."
                );

                return View(model);
            }


            if (receiver.Id == sender.Id)
            {
                ModelState.AddModelError(
                    nameof(model.ReceiverUserName),
                    "Kendinize mesaj gönderemezsiniz."
                );

                return View(model);
            }


            var message = new Message
            {
                // Mesajın kalıcı tenant bilgisi
                CompanyId = sender.CompanyId,

                SenderId = sender.Id,
                ReceiverId = receiver.Id,
                Subject = model.Subject,
                Content = model.Content,
                SentDate = DateTime.Now,
                IsRead = false
            };


            _context.Messages.Add(message);

            await _context.SaveChangesAsync();


            // =====================================================
            // AUDIT LOG
            // =====================================================

            var auditLog = new AuditLog
            {
                UserId = sender.Id,

                UserName =
                    sender.UserName ?? string.Empty,

                Action =
                    "SendMessage",

                ControllerName =
                    "Message",

                IpAddress =
                    HttpContext.Connection
                        .RemoteIpAddress?
                        .ToString()
                    ?? "Unknown",

                CreatedDate =
                    DateTime.Now,

                IsSuccess =
                    true,

                Description =
                    $"Mesaj ID {message.MessageId}, " +
                    $"{receiver.UserName} kullanıcısına gönderildi."
            };


            _context.AuditLogs.Add(auditLog);

            await _context.SaveChangesAsync();


            // =====================================================
            // NOTIFICATION SETTINGS
            // =====================================================

            var notificationSettings =
                await _notificationSettingsService
                    .GetSettingsAsync();


            // =====================================================
            // SIGNALR
            // =====================================================
            //
            // Mesaj her durumda veritabanına kaydedilir.
            //
            // Ancak anlık uygulama içi bildirim için:
            //
            // 1) Uygulama içi bildirimler açık olmalı
            // 2) Mesaj bildirimleri açık olmalı
            //
            // =====================================================

            if (notificationSettings.EnableInAppNotifications &&
                notificationSettings.EnableMessageNotifications)
            {
                await _hubContext.Clients
                    .User(receiver.Id)
                    .SendAsync(
                        "ReceiveMessageNotification",
                        sender.UserName,
                        message.Subject,
                        message.MessageId
                    );
            }


            TempData["SuccessMessage"] =
                "Mesaj başarıyla gönderildi.";


            return RedirectToAction(
                nameof(Outbox)
            );
        }


        // =========================================================
        // GELEN KUTUSU
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> Inbox(
            string? search,
            string? filter)
        {
            var currentUser =
                await GetCurrentTenantUserAsync();

            if (currentUser == null)
            {
                return Forbid();
            }


            var messages =
                await (
                    from message in _context.Messages

                    join sender in _context.Users
                        on message.SenderId equals sender.Id

                    where
                        // Mesaj bu tenant'a ait olmalı
                        message.CompanyId == currentUser.CompanyId

                        // Kullanıcının gelen mesajı olmalı
                        && message.ReceiverId == currentUser.Id

                        && !message.IsDeletedByReceiver

                        && (
                            string.IsNullOrWhiteSpace(search)

                            || message.Subject.Contains(search)

                            || sender.UserName!.Contains(search)
                        )

                        && (
                            string.IsNullOrWhiteSpace(filter)

                            || filter == "all"

                            || (
                                filter == "unread"
                                && !message.IsRead
                            )

                            || (
                                filter == "read"
                                && message.IsRead
                            )

                            || (
                                filter == "starred"
                                && message.IsStarredByReceiver
                            )
                        )

                    orderby
                        message.SentDate descending

                    select new InboxMessageViewModel
                    {
                        MessageId =
                            message.MessageId,

                        SenderUserName =
                            sender.UserName!,

                        Subject =
                            message.Subject,

                        SentDate =
                            message.SentDate,

                        IsRead =
                            message.IsRead,

                        IsStarred =
                            message.IsStarredByReceiver
                    }

                ).ToListAsync();


            return View(messages);
        }


        // =========================================================
        // GELEN MESAJ DETAYI
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var currentUser =
                await GetCurrentTenantUserAsync();

            if (currentUser == null)
            {
                return Forbid();
            }


            var result =
                await (
                    from messageItem in _context.Messages

                    join senderUser in _context.Users
                        on messageItem.SenderId equals senderUser.Id

                    where
                        messageItem.MessageId == id

                        // TENANT
                        && messageItem.CompanyId ==
                           currentUser.CompanyId

                        // Mesaj gerçekten bu kullanıcıya gelmiş olmalı
                        && messageItem.ReceiverId ==
                           currentUser.Id

                        // Kullanıcı kendi Inbox'ından silmişse
                        // URL ile tekrar açamasın
                        && !messageItem.IsDeletedByReceiver

                    select new
                    {
                        Message = messageItem,
                        Sender = senderUser
                    }

                ).FirstOrDefaultAsync();


            if (result == null)
            {
                return NotFound();
            }


            var message =
                result.Message;

            var sender =
                result.Sender;


            if (!message.IsRead)
            {
                message.IsRead = true;

                await _context.SaveChangesAsync();
            }


            var model =
                new MessageDetailViewModel
                {
                    MessageId =
                        message.MessageId,

                    SenderUserName =
                        sender.UserName
                        ?? string.Empty,

                    Subject =
                        message.Subject,

                    Content =
                        message.Content,

                    SentDate =
                        message.SentDate,

                    IsRead =
                        message.IsRead
                };


            return View(model);
        }


        // =========================================================
        // GİDEN KUTUSU
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> Outbox()
        {
            var currentUser =
                await GetCurrentTenantUserAsync();

            if (currentUser == null)
            {
                return Forbid();
            }


            var messages =
                await (
                    from message in _context.Messages

                    join receiver in _context.Users
                        on message.ReceiverId equals receiver.Id

                    where
                        // TENANT
                        message.CompanyId ==
                        currentUser.CompanyId

                        // Kullanıcı gönderen olmalı
                        && message.SenderId ==
                           currentUser.Id

                        && !message.IsDeletedBySender

                    orderby
                        message.SentDate descending

                    select new OutboxMessageViewModel
                    {
                        MessageId =
                            message.MessageId,

                        ReceiverUserName =
                            receiver.UserName!,

                        Subject =
                            message.Subject,

                        SentDate =
                            message.SentDate,

                        IsRead =
                            message.IsRead,

                        IsStarred =
                            message.IsStarredBySender
                    }

                ).ToListAsync();


            return View(messages);
        }


        // =========================================================
        // GİDEN MESAJ DETAYI
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> OutboxDetail(int id)
        {
            var currentUser =
                await GetCurrentTenantUserAsync();

            if (currentUser == null)
            {
                return Forbid();
            }


            var message =
                await _context.Messages
                    .FirstOrDefaultAsync(x =>

                        x.MessageId == id

                        // TENANT
                        && x.CompanyId ==
                           currentUser.CompanyId

                        // Gönderen bu kullanıcı olmalı
                        && x.SenderId ==
                           currentUser.Id

                        // Kullanıcı mesajı silmişse
                        // URL'den tekrar açamasın
                        && !x.IsDeletedBySender
                    );


            if (message == null)
            {
                return NotFound();
            }


            return View(message);
        }


        // =========================================================
        // YANITLA - GET
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> Reply(int id)
        {
            var currentUser =
                await GetCurrentTenantUserAsync();

            if (currentUser == null)
            {
                return Forbid();
            }


            var result =
                await (
                    from messageItem in _context.Messages

                    join senderUser in _context.Users
                        on messageItem.SenderId equals senderUser.Id

                    where
                        messageItem.MessageId == id

                        // Mesaj aynı tenant'ın mesajı olmalı
                        && messageItem.CompanyId ==
                           currentUser.CompanyId

                        // Bu kullanıcı mesajı alan kişi olmalı
                        && messageItem.ReceiverId ==
                           currentUser.Id

                        && !messageItem.IsDeletedByReceiver

                    select new
                    {
                        Message = messageItem,
                        Sender = senderUser
                    }

                ).FirstOrDefaultAsync();


            if (result == null)
            {
                return NotFound();
            }


            // Mesaj geçmişte aynı tenant'ta oluşturulmuş olabilir.
            // Ancak gönderen sonradan başka firmaya taşındıysa
            // artık yanıt gönderilmemeli.
            if (!result.Sender.IsActive ||
                result.Sender.CompanyId !=
                currentUser.CompanyId)
            {
                TempData["ErrorMessage"] =
                    "Bu kullanıcıya artık yanıt gönderemezsiniz.";

                return RedirectToAction(
                    nameof(Detail),
                    new { id }
                );
            }


            var model =
                new ReplyMessageViewModel
                {
                    ReceiverUserName =
                        result.Sender.UserName
                        ?? string.Empty,

                    Subject =
                        $"Re: {result.Message.Subject}"
                };


            return View(model);
        }


        // =========================================================
        // YANITLA - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reply(
     ReplyMessageViewModel model)
        {
            var sender =
                await GetCurrentTenantUserAsync();

            if (sender == null)
            {
                return Forbid();
            }


            if (!ModelState.IsValid)
            {
                return View(model);
            }


            var receiver =
                await _userManager.FindByNameAsync(
                    model.ReceiverUserName
                );


            // TENANT + ACTIVE KONTROLÜ
            if (receiver == null ||
                receiver.CompanyId != sender.CompanyId ||
                !receiver.IsActive)
            {
                ModelState.AddModelError(
                    nameof(model.ReceiverUserName),
                    "Alıcı kullanıcı bulunamadı veya firmanıza ait değil."
                );

                return View(model);
            }


            if (receiver.Id == sender.Id)
            {
                ModelState.AddModelError(
                    nameof(model.ReceiverUserName),
                    "Kendinize mesaj gönderemezsiniz."
                );

                return View(model);
            }


            var message = new Message
            {
                CompanyId = sender.CompanyId,

                SenderId = sender.Id,
                ReceiverId = receiver.Id,
                Subject = model.Subject,
                Content = model.Content,
                SentDate = DateTime.Now,
                IsRead = false
            };


            _context.Messages.Add(message);

            await _context.SaveChangesAsync();


            // =====================================================
            // AUDIT LOG
            // =====================================================

            var auditLog = new AuditLog
            {
                UserId = sender.Id,

                UserName =
                    sender.UserName ?? string.Empty,

                Action =
                    "ReplyMessage",

                ControllerName =
                    "Message",

                IpAddress =
                    HttpContext.Connection
                        .RemoteIpAddress?
                        .ToString()
                    ?? "Unknown",

                CreatedDate =
                    DateTime.Now,

                IsSuccess =
                    true,

                Description =
                    $"Mesaj ID {message.MessageId}, " +
                    $"{receiver.UserName} kullanıcısına " +
                    $"yanıt olarak gönderildi."
            };


            _context.AuditLogs.Add(auditLog);

            await _context.SaveChangesAsync();


            // =====================================================
            // NOTIFICATION SETTINGS
            // =====================================================

            var notificationSettings =
                await _notificationSettingsService
                    .GetSettingsAsync();


            // =====================================================
            // SIGNALR
            // =====================================================

            if (notificationSettings.EnableInAppNotifications &&
                notificationSettings.EnableMessageNotifications)
            {
                await _hubContext.Clients
                    .User(receiver.Id)
                    .SendAsync(
                        "ReceiveMessageNotification",
                        sender.UserName,
                        message.Subject,
                        message.MessageId
                    );
            }


            TempData["SuccessMessage"] =
                "Yanıt başarıyla gönderildi.";


            return RedirectToAction(
                nameof(Inbox)
            );
        }


        // =========================================================
        // GELEN KUTUSUNDAN SİL
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFromInbox(int id)
        {
            var currentUser =
                await GetCurrentTenantUserAsync();

            if (currentUser == null)
            {
                return Forbid();
            }


            var message =
                await _context.Messages
                    .FirstOrDefaultAsync(x =>

                        x.MessageId == id

                        && x.CompanyId ==
                           currentUser.CompanyId

                        && x.ReceiverId ==
                           currentUser.Id

                        && !x.IsDeletedByReceiver
                    );


            if (message == null)
            {
                return NotFound();
            }


            message.IsDeletedByReceiver =
                true;


            var auditLog = new AuditLog
            {
                UserId =
                    currentUser.Id,

                UserName =
                    currentUser.UserName
                    ?? string.Empty,

                Action =
                    "DeleteMessage",

                ControllerName =
                    "Message",

                IpAddress =
                    HttpContext.Connection
                        .RemoteIpAddress?
                        .ToString()
                    ?? "Unknown",

                CreatedDate =
                    DateTime.Now,

                IsSuccess =
                    true,

                Description =
                    $"Mesaj ID {message.MessageId} " +
                    $"gelen kutusundan silindi."
            };


            _context.AuditLogs.Add(auditLog);

            await _context.SaveChangesAsync();


            return RedirectToAction(
                nameof(Inbox)
            );
        }


        // =========================================================
        // GİDEN KUTUSUNDAN SİL
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFromOutbox(int id)
        {
            var currentUser =
                await GetCurrentTenantUserAsync();

            if (currentUser == null)
            {
                return Forbid();
            }


            var message =
                await _context.Messages
                    .FirstOrDefaultAsync(x =>

                        x.MessageId == id

                        && x.CompanyId ==
                           currentUser.CompanyId

                        && x.SenderId ==
                           currentUser.Id

                        && !x.IsDeletedBySender
                    );


            if (message == null)
            {
                return NotFound();
            }


            message.IsDeletedBySender =
                true;


            var auditLog = new AuditLog
            {
                UserId =
                    currentUser.Id,

                UserName =
                    currentUser.UserName
                    ?? string.Empty,

                Action =
                    "DeleteMessage",

                ControllerName =
                    "Message",

                IpAddress =
                    HttpContext.Connection
                        .RemoteIpAddress?
                        .ToString()
                    ?? "Unknown",

                CreatedDate =
                    DateTime.Now,

                IsSuccess =
                    true,

                Description =
                    $"Mesaj ID {message.MessageId} " +
                    $"giden kutusundan silindi."
            };


            _context.AuditLogs.Add(auditLog);

            await _context.SaveChangesAsync();


            return RedirectToAction(
                nameof(Outbox)
            );
        }


        // =========================================================
        // GELEN MESAJ YILDIZ
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStarInbox(int id)
        {
            var currentUser =
                await GetCurrentTenantUserAsync();

            if (currentUser == null)
            {
                return Forbid();
            }


            var message =
                await _context.Messages
                    .FirstOrDefaultAsync(x =>

                        x.MessageId == id

                        && x.CompanyId ==
                           currentUser.CompanyId

                        && x.ReceiverId ==
                           currentUser.Id

                        && !x.IsDeletedByReceiver
                    );


            if (message == null)
            {
                return NotFound();
            }


            message.IsStarredByReceiver =
                !message.IsStarredByReceiver;


            var auditLog = new AuditLog
            {
                UserId =
                    currentUser.Id,

                UserName =
                    currentUser.UserName
                    ?? string.Empty,

                Action =
                    message.IsStarredByReceiver
                        ? "StarMessage"
                        : "UnstarMessage",

                ControllerName =
                    "Message",

                IpAddress =
                    HttpContext.Connection
                        .RemoteIpAddress?
                        .ToString()
                    ?? "Unknown",

                CreatedDate =
                    DateTime.Now,

                IsSuccess =
                    true,

                Description =
                    message.IsStarredByReceiver

                        ? $"Mesaj ID {message.MessageId} " +
                          $"gelen kutusunda yıldızlandı."

                        : $"Mesaj ID {message.MessageId} " +
                          $"gelen kutusunda yıldızdan çıkarıldı."
            };


            _context.AuditLogs.Add(auditLog);

            await _context.SaveChangesAsync();


            return RedirectToAction(
                nameof(Inbox)
            );
        }


        // =========================================================
        // GİDEN MESAJ YILDIZ
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStarOutbox(int id)
        {
            var currentUser =
                await GetCurrentTenantUserAsync();

            if (currentUser == null)
            {
                return Forbid();
            }


            var message =
                await _context.Messages
                    .FirstOrDefaultAsync(x =>

                        x.MessageId == id

                        && x.CompanyId ==
                           currentUser.CompanyId

                        && x.SenderId ==
                           currentUser.Id

                        && !x.IsDeletedBySender
                    );


            if (message == null)
            {
                return NotFound();
            }


            message.IsStarredBySender =
                !message.IsStarredBySender;


            var auditLog = new AuditLog
            {
                UserId =
                    currentUser.Id,

                UserName =
                    currentUser.UserName
                    ?? string.Empty,

                Action =
                    message.IsStarredBySender
                        ? "StarMessage"
                        : "UnstarMessage",

                ControllerName =
                    "Message",

                IpAddress =
                    HttpContext.Connection
                        .RemoteIpAddress?
                        .ToString()
                    ?? "Unknown",

                CreatedDate =
                    DateTime.Now,

                IsSuccess =
                    true,

                Description =
                    message.IsStarredBySender

                        ? $"Mesaj ID {message.MessageId} " +
                          $"giden kutusunda yıldızlandı."

                        : $"Mesaj ID {message.MessageId} " +
                          $"giden kutusunda yıldızdan çıkarıldı."
            };


            _context.AuditLogs.Add(auditLog);

            await _context.SaveChangesAsync();


            return RedirectToAction(
                nameof(Outbox)
            );
        }


        // =========================================================
        // YILDIZLI MESAJLAR
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> Starred()
        {
            var currentUser =
                await GetCurrentTenantUserAsync();

            if (currentUser == null)
            {
                return Forbid();
            }


            var receivedMessages =

                from message in _context.Messages

                join sender in _context.Users
                    on message.SenderId equals sender.Id

                where
                    // TENANT
                    message.CompanyId ==
                    currentUser.CompanyId

                    && message.ReceiverId ==
                       currentUser.Id

                    && message.IsStarredByReceiver

                    && !message.IsDeletedByReceiver

                select new StarredMessageViewModel
                {
                    MessageId =
                        message.MessageId,

                    OtherUserName =
                        sender.UserName!,

                    Subject =
                        message.Subject,

                    SentDate =
                        message.SentDate,

                    IsRead =
                        message.IsRead,

                    MessageType =
                        "Gelen"
                };


            var sentMessages =

                from message in _context.Messages

                join receiver in _context.Users
                    on message.ReceiverId equals receiver.Id

                where
                    // TENANT
                    message.CompanyId ==
                    currentUser.CompanyId

                    && message.SenderId ==
                       currentUser.Id

                    && message.IsStarredBySender

                    && !message.IsDeletedBySender

                select new StarredMessageViewModel
                {
                    MessageId =
                        message.MessageId,

                    OtherUserName =
                        receiver.UserName!,

                    Subject =
                        message.Subject,

                    SentDate =
                        message.SentDate,

                    IsRead =
                        message.IsRead,

                    MessageType =
                        "Giden"
                };


            var messages =
                await receivedMessages
                    .Concat(sentMessages)
                    .OrderByDescending(
                        x => x.SentDate
                    )
                    .ToListAsync();


            return View(messages);
        }
    }
}