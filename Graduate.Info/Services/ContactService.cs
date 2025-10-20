using Graduate.Application.Contracts.Admin;
using Graduate.Application.Contracts.Contact;
using Graduate.Application.Interfaces.IServices;
using Graduate.Data.Models;
using Graduate.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graduate.Info.Services
{
    public class ContactService : IContactService
    {
        private readonly HireDataContext _context;

        public ContactService(HireDataContext context)
        {
            _context = context;
        }

        public async Task AddMessageAsync(ContactMessageRequest request)
        {
            var message = new ContactMessage
            {
                Name = request.Name,
                Message = request.Message,
                Address = request.Address,
                City = request.City,
                Region = request.Region,
                PostalCode = request.PostalCode,
                Country = request.Country,
                Phone = request.Phone,
                Email = request.Email,
                SentAt = DateTime.UtcNow
            };

            _context.ContactMessages.Add(message);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ContactMessage>> GetAllMessagesAsync()
        {
            return await _context.ContactMessages.OrderByDescending(m => m.SentAt).ToListAsync();
        }
        public async Task SaveMessageAsync(ContactRequest request)
        {
            var message = new ContactMessage
            {
                Name = request.Name,
                Message = request.Message,
                Address = request.Address,
                City = request.City,
                Region = request.Region,
                PostalCode = request.PostalCode,
                Country = request.Country,
                Phone = request.Phone,
                Email = request.Email,
                SentAt = DateTime.UtcNow
            };

            _context.ContactMessages.Add(message);
            await _context.SaveChangesAsync();
        }
    }
}
