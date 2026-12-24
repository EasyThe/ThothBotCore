using System;

namespace ThothBotCore.Models.SMITE2
{
    public class Smite2NewsModel
    {
        public int id { get; set; }
        public string title { get; set; }
        public string slug { get; set; }
        public DateTime publishedAt { get; set; }
        public string content { get; set; }
        public HeaderImage header_image { get; set; }

        public class HeaderImage
        {
            public string url { get; set; }
        }
    }
}
