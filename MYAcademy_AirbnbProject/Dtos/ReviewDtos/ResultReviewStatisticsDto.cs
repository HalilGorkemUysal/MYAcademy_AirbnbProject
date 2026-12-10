namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class ResultReviewStatisticsDto
    {
        // Ortalama Puan
        public double AverageRating { get; set; }
        public int PublishedCount { get; set; }

        // Toplam Değerlendirme
        public int TotalCount { get; set; }
        public int Last30DaysCount { get; set; }

        // Onay Bekleyen
        public int PendingCount { get; set; }
        public DateTime? OldestPendingDate { get; set; }

        // Gizlenen (reddedilen + pasif)
        public int HiddenCount { get; set; }
        public int RejectedCount { get; set; }
        public int InactiveCount { get; set; }

        // Olumlu Oran
        public int PositiveRate { get; set; }
        public int PositiveCount { get; set; }
    }
}
