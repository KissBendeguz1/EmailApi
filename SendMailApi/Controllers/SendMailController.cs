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
        public async Task<IActionResult> SendMail([FromBody] SendMailDto sendMailDto)
        {
            try
            {
                send.SendMail(sendMailDto);
                var savedEmail = new SaveMailDto
                {
                    Id = Guid.NewGuid(),
                    To = sendMailDto.To,
                    Subject = sendMailDto.Subject,
                    Body = sendMailDto.Body,
                    RegTime = DateTime.Now
                };

                await send.SaveEmail(savedEmail);
                return Ok(new { message = "Email sikeresen elküldve és elmentve.", Email = savedEmail });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { message = "Hiba történt az email elküldésekor.", error = e.Message });

            }

        }
    }
}
