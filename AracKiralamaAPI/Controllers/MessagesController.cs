using AracKiralamaAPI.DTOs;
using AracKiralamaAPI.Hubs;
using AracKiralamaAPI.Mapping;
using AracKiralamaAPI.Models;
using AracKiralamaAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace AracKiralamaAPI.Controllers
{
    public class MessagesController : BaseController
    {
        private readonly MessageRepository _messageRepository;
        private readonly IHubContext<AdminHub> _hub;

        public MessagesController(MessageRepository messageRepository, IHubContext<AdminHub> hub)
        {
            _messageRepository = messageRepository;
            _hub = hub;
        }

        [HttpPost]
        public async Task<IActionResult> Send([FromBody] MessageDto dto)
        {
            var message = new ContactMessage
            {
                Name = dto.Name.Trim(),
                Email = dto.Email.Trim(),
                Subject = dto.Subject.Trim(),
                Message = dto.Message.Trim()
            };
            await _messageRepository.AddAsync(message);
            await _messageRepository.SaveChangesAsync();
            await _hub.Notify("NewContactMessage", new { id = message.Id, name = message.Name, subject = message.Subject, time = DateTime.Now.ToString("HH:mm") });
            return Done("Mesajınız bize ulaştı. En kısa sürede dönüş yapacağız.");
        }

        [Authorize(Roles = RoleNames.Panel)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool unread = false)
        {
            var list = unread
                ? await _messageRepository.GetAllAsync(m => !m.IsRead)
                : await _messageRepository.GetAllAsync();
            return Ok(list.Select(m => m.ToDto()));
        }

        [Authorize(Roles = RoleNames.Panel)]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var message = await _messageRepository.GetByIdAsync(id);
            if (message == null)
                return NotFound(new { message = "Mesaj bulunamadı." });

            if (!message.IsRead)
            {
                message.IsRead = true;
                _messageRepository.Update(message);
                await _messageRepository.SaveChangesAsync();
            }
            return Ok(message.ToDto());
        }

        [Authorize(Roles = RoleNames.Panel)]
        [HttpPatch("{id:int}/toggle-read")]
        public async Task<IActionResult> ToggleRead(int id)
        {
            var message = await _messageRepository.GetByIdAsync(id);
            if (message == null)
                return NotFound(new { message = "Mesaj bulunamadı." });

            message.IsRead = !message.IsRead;
            _messageRepository.Update(message);
            await _messageRepository.SaveChangesAsync();
            return Done(message.IsRead ? "Okundu olarak işaretlendi." : "Okunmadı olarak işaretlendi.", new { value = message.IsRead });
        }

        [Authorize(Roles = RoleNames.Panel)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var message = await _messageRepository.GetByIdAsync(id);
            if (message == null)
                return NotFound(new { message = "Mesaj bulunamadı." });

            _messageRepository.Remove(message);
            await _messageRepository.SaveChangesAsync();
            return Done("Mesaj silindi.");
        }
    }
}
