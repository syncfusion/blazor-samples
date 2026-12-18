using System;
using System.Collections.ObjectModel;

namespace BlazorDemos.Pages.Grid
{
    public class PostAnalyticsData
    {
        public string PostID { get; set; } = string.Empty;
        public string Platform { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public DateTime PostedDate { get; set; }
        public int Likes { get; set; }
        public int Comments { get; set; }
        public int Shares { get; set; }
        public int Reach { get; set; }
        public string EngagementRate { get; set; } = string.Empty;
        public string Campaign { get; set; } = string.Empty;

        public static Collection<PostAnalyticsData> GetAllRecords()
        {
            return new Collection<PostAnalyticsData>
            {
                new() { PostID = "P1001", Platform = "SocialANB", ContentType = "Image", PostedDate = new DateTime(2026, 4, 1), Likes = 1200, Comments = 85, Shares = 40, Reach = 15000, EngagementRate = "8.5%", Campaign = "Summer Sale" },
                new() { PostID = "P1002", Platform = "VideoPlatform", ContentType = "Video", PostedDate = new DateTime(2026, 4, 2), Likes = 980, Comments = 120, Shares = 60, Reach = 17000, EngagementRate = "7.8%", Campaign = "Brand Awareness" },
                new() { PostID = "P1003", Platform = "NetworkCN", ContentType = "Text", PostedDate = new DateTime(2026, 4, 3), Likes = 450, Comments = 30, Shares = 90, Reach = 9000, EngagementRate = "6.3%", Campaign = "Product Launch" },
                new() { PostID = "P1004", Platform = "BusinessDNet", ContentType = "Article", PostedDate = new DateTime(2026, 4, 4), Likes = 700, Comments = 45, Shares = 25, Reach = 12000, EngagementRate = "5.8%", Campaign = "Hiring Drive" },
                new() { PostID = "P1005", Platform = "SocialANB", ContentType = "Reel", PostedDate = new DateTime(2026, 4, 5), Likes = 2300, Comments = 150, Shares = 120, Reach = 40000, EngagementRate = "10.2%", Campaign = "Festive Promo" },
                new() { PostID = "P1006", Platform = "VideoPlatform", ContentType = "Video", PostedDate = new DateTime(2026, 4, 6), Likes = 1800, Comments = 210, Shares = 95, Reach = 50000, EngagementRate = "9.1%", Campaign = "Tutorial Series" },
                new() { PostID = "P1007", Platform = "SocialANB", ContentType = "Image", PostedDate = new DateTime(2026, 4, 7), Likes = 650, Comments = 55, Shares = 30, Reach = 11000, EngagementRate = "6.9%", Campaign = "Brand Awareness" },
                new() { PostID = "P1008", Platform = "NetworkCN", ContentType = "Poll", PostedDate = new DateTime(2026, 4, 8), Likes = 300, Comments = 70, Shares = 40, Reach = 8000, EngagementRate = "5.5%", Campaign = "User Engagement" },
                new() { PostID = "P1009", Platform = "BusinessDNet", ContentType = "Video", PostedDate = new DateTime(2026, 4, 9), Likes = 820, Comments = 65, Shares = 35, Reach = 14000, EngagementRate = "7.2%", Campaign = "Corporate Branding" },
                new() { PostID = "P1010", Platform = "SocialANB", ContentType = "Story", PostedDate = new DateTime(2026, 4, 10), Likes = 900, Comments = 25, Shares = 10, Reach = 18000, EngagementRate = "5.1%", Campaign = "Flash Sale" },
                new() { PostID = "P1011", Platform = "VideoPlatform F", ContentType = "Short", PostedDate = new DateTime(2026, 4, 11), Likes = 2100, Comments = 140, Shares = 80, Reach = 38000, EngagementRate = "8.9%", Campaign = "Viral Campaign" },
                new() { PostID = "P1012", Platform = "SocialANB", ContentType = "Live", PostedDate = new DateTime(2026, 4, 12), Likes = 1100, Comments = 250, Shares = 75, Reach = 26000, EngagementRate = "9.5%", Campaign = "Live Event" },
                new() { PostID = "P1013", Platform = "NetworkCN", ContentType = "Thread", PostedDate = new DateTime(2026, 4, 13), Likes = 520, Comments = 45, Shares = 110, Reach = 10500, EngagementRate = "7.0%", Campaign = "Education Series" },
                new() { PostID = "P1014", Platform = "SocialANB", ContentType = "Carousel", PostedDate = new DateTime(2026, 4, 14), Likes = 1500, Comments = 95, Shares = 70, Reach = 23000, EngagementRate = "8.0%", Campaign = "Product Showcase" },
                new() { PostID = "P1015", Platform = "BusinessDNet", ContentType = "Infographic", PostedDate = new DateTime(2026, 4, 15), Likes = 670, Comments = 40, Shares = 60, Reach = 13500, EngagementRate = "6.4%", Campaign = "Market Insights" },
                new() { PostID = "P1016", Platform = "SocialANB", ContentType = "Video", PostedDate = new DateTime(2026, 4, 16), Likes = 1200, Comments = 130, Shares = 50, Reach = 20000, EngagementRate = "7.5%", Campaign = "Ad Campaign" },
                new() { PostID = "P1017", Platform = "NetworkCN", ContentType = "GIF", PostedDate = new DateTime(2026, 4, 17), Likes = 400, Comments = 20, Shares = 45, Reach = 7500, EngagementRate = "5.0%", Campaign = "Fun Campaign" },
                new() { PostID = "P1018", Platform = "SocialANB", ContentType = "Reel", PostedDate = new DateTime(2026, 4, 18), Likes = 2600, Comments = 180, Shares = 140, Reach = 42000, EngagementRate = "10.8%", Campaign = "Influencer Collab" },
                new() { PostID = "P1019", Platform = "VideoPlatform", ContentType = "Video", PostedDate = new DateTime(2026, 4, 19), Likes = 1700, Comments = 200, Shares = 90, Reach = 36000, EngagementRate = "8.7%", Campaign = "Tutorial Series" },
                new() { PostID = "P1020", Platform = "BusinessNF", ContentType = "Post", PostedDate = new DateTime(2026, 4, 20), Likes = 720, Comments = 55, Shares = 33, Reach = 14500, EngagementRate = "6.6%", Campaign = "Company Update" },
                new() { PostID = "P1021", Platform = "SocialANB", ContentType = "Image", PostedDate = new DateTime(2026, 4, 21), Likes = 890, Comments = 60, Shares = 40, Reach = 15500, EngagementRate = "6.8%", Campaign = "Promo Ad" },
                new() { PostID = "P1022", Platform = "SocialANB", ContentType = "Story", PostedDate = new DateTime(2026, 4, 22), Likes = 950, Comments = 22, Shares = 12, Reach = 19000, EngagementRate = "5.3%", Campaign = "Daily Engagement" },
                new() { PostID = "P1023", Platform = "NetworkCN", ContentType = "Text", PostedDate = new DateTime(2026, 4, 23), Likes = 370, Comments = 18, Shares = 55, Reach = 7000, EngagementRate = "5.2%", Campaign = "Awareness Campaign" },
                new() { PostID = "P1024", Platform = "BusinessDNet", ContentType = "Article", PostedDate = new DateTime(2026, 4, 24), Likes = 810, Comments = 70, Shares = 65, Reach = 16000, EngagementRate = "7.1%", Campaign = "Thought Leadership" },
                new() { PostID = "P1025", Platform = "VideoPlatform F", ContentType = "Short", PostedDate = new DateTime(2026, 4, 25), Likes = 2200, Comments = 160, Shares = 100, Reach = 39000, EngagementRate = "9.3%", Campaign = "Viral Shorts" },
                new() { PostID = "P1026", Platform = "SocialANB", ContentType = "Carousel", PostedDate = new DateTime(2026, 4, 26), Likes = 1450, Comments = 110, Shares = 85, Reach = 25000, EngagementRate = "8.4%", Campaign = "Product Showcase" },
                new() { PostID = "P1027", Platform = "SocialANB", ContentType = "Live", PostedDate = new DateTime(2026, 4, 27), Likes = 1250, Comments = 300, Shares = 120, Reach = 30000, EngagementRate = "9.8%", Campaign = "Live Launch" },
                new() { PostID = "P1028", Platform = "NetworkCN", ContentType = "Thread", PostedDate = new DateTime(2026, 4, 28), Likes = 600, Comments = 50, Shares = 130, Reach = 11000, EngagementRate = "7.6%", Campaign = "Education Series" },
                new() { PostID = "P1029", Platform = "BusinessDNet", ContentType = "Infographic", PostedDate = new DateTime(2026, 4, 29), Likes = 780, Comments = 60, Shares = 70, Reach = 15000, EngagementRate = "7.0%", Campaign = "Business Insights" },
                new() { PostID = "P1030", Platform = "VideoPlatform", ContentType = "Video", PostedDate = new DateTime(2026, 4, 30), Likes = 1900, Comments = 230, Shares = 105, Reach = 42000, EngagementRate = "9.0%", Campaign = "Product Review" }
            };
        }
    }
}
