using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingnalR.WebUI.Dtos.ContactDtos
{
    public class UpdateContactDto
    {
        public int ContactUsId { get; set; }
        public string ContactUsLocation { get; set; }
        public string ContactUsPhone { get; set; }
        public string ContactUsMail { get; set; }
        public string FooterTitle { get; set; }
        public string FooterDescription { get; set; }
        public string OpenDays { get; set; }
        public string OpenDaysDescription { get; set; }

        public string OpenHours { get; set; }
    }
}
