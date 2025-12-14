namespace RapidApiPalatinHotel.Models
{
    public class HomePageViewModel
    {
        public List<BookingViewModel.Result> Hotels { get; set; }
        public PoolViewModel PoolData { get; set; }
        public List<Class1> TopMovies { get; set; }
        public List<BookingViewModel.Article> NewsArticles { get; set; }
    }
}
