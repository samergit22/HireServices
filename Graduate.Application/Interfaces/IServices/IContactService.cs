using Graduate.Application.Contracts.Admin;
using Graduate.Application.Contracts.Contact;
using Graduate.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graduate.Application.Interfaces.IServices
{
    public interface IContactService
    {
        Task AddMessageAsync(ContactMessageRequest request);
        Task<IEnumerable<ContactMessage>> GetAllMessagesAsync();
        Task SaveMessageAsync(ContactRequest request);

    }
}
