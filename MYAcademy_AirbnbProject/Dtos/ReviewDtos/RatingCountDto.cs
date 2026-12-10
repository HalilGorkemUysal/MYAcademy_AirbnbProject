namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class RatingCountDto
    {
        public int Star { get; set; }       // 5, 4, 3, 2, 1
        public int Count { get; set; }      // o yıldızı veren yorum sayısı
        public int Percent { get; set; }    // toplam içindeki payı (%)
    }
}
