using Graduate.Application.Contracts.Email;
using Graduate.Application.Helpers.Emails;
using Graduate.Application.Interfaces.IServices;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using MimeKit.Text;


namespace Graduate.Infrastructure.Migrations.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly IEmailServices _services;
        public EmailController(IEmailServices emailServices) 
        {
            _services = emailServices;
        }
        [HttpPost]
        public IActionResult SendEmail(EmailDTO emailDTO)
        {
            IEmailStructure email = new ConfirmEmail(emailDTO.Body, emailDTO.To, emailDTO.Subject);
            _services.SendEmail(email);

            return Ok(new { message = "Email sent successfully." });
        }
    }
}
