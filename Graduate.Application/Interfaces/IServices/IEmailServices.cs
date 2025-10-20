using Graduate.Application.Helpers.Emails;

namespace Graduate.Application.Interfaces.IServices
{
    public interface IEmailServices
    {
         public Task SendEmail(IEmailStructure emailStructure);
        //void SendEmail(EmailDTO request);
    }
}
