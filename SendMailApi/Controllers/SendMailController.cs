using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SendMailApi.Models.Dtos;
using SendMailApi.Services.Interfaces;

namespace SendMailApi.Controllers
{
    [Route("mail")]
    [ApiController]
    public class SendMailController : ControllerBase
    {
        private readonly ISend send;

        public SendMailController(ISend send)
        {
            this.send = send;
        }

        [HttpPost]
        public IActionResult SendMail([FromBody] SendMailDto sendMailDto)
        {
            send.SendMail(sendMailDto);
            return StatusCode(201,new {message  = "Siekres küldése" });
        }
    }
}
