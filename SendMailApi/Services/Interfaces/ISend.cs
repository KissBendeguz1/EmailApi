using SendMailApi.Models.Dtos;

namespace SendMailApi.Services.Interfaces
{
    public interface ISend
    {
        void SendMail(SendMailDto sendMailDto);
        Task SaveEmail(SaveMailDto saveMailDto);
    }
}
