namespace SendMailApi.Models.Dtos
{
    public class SaveMailDto
    {
        public Guid Id { get; set; }
        public string To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public DateTime RegTime { get; set; }
    }
}
