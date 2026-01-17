using System.Threading.Tasks;

namespace UserManagement.Core
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
    }
}
