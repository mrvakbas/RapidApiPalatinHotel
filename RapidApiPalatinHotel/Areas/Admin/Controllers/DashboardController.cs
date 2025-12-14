using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RapidApiPalatinHotel.Models;
using System.Text.Json;


namespace RapidApiPalatinHotel.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        public async Task<IActionResult> Index()
        {
            //try-eur
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://currency-conversion-and-exchange-rates.p.rapidapi.com/convert?from=EUR&to=TRY&amount=1"),
                Headers =
                    {
                        { "x-rapidapi-key", "d7f19d1bf5msh50a60de510327f9p1566d2jsn0cf89b447924" },
                        { "x-rapidapi-host", "currency-conversion-and-exchange-rates.p.rapidapi.com" },
                    },
            };
            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<PoolViewModel>(body);
                ViewBag.eur = value.Info.rate;
            }

            //try-usd
            var client2 = new HttpClient();
            var request2 = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://currency-conversion-and-exchange-rates.p.rapidapi.com/convert?from=USD&to=TRY&amount=1"),
                Headers =
                    {
                        { "x-rapidapi-key", "d7f19d1bf5msh50a60de510327f9p1566d2jsn0cf89b447924" },
                        { "x-rapidapi-host", "currency-conversion-and-exchange-rates.p.rapidapi.com" },
                    },
            };
            using (var response2 = await client2.SendAsync(request2))
            {
                response2.EnsureSuccessStatusCode();
                var body2 = await response2.Content.ReadAsStringAsync();
                var value2 = JsonConvert.DeserializeObject<PoolViewModel>(body2);
                ViewBag.usd = value2.Info.rate;
            }

            //try-gbp
            var client3 = new HttpClient();
            var request3 = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://currency-conversion-and-exchange-rates.p.rapidapi.com/convert?from=GBP&to=TRY&amount=1"),
                Headers =
                    {
                        { "x-rapidapi-key", "d7f19d1bf5msh50a60de510327f9p1566d2jsn0cf89b447924" },
                        { "x-rapidapi-host", "currency-conversion-and-exchange-rates.p.rapidapi.com" },
                    },
            };
            using (var response3 = await client3.SendAsync(request3))
            {
                response3.EnsureSuccessStatusCode();
                var body3 = await response3.Content.ReadAsStringAsync();
                var value3 = JsonConvert.DeserializeObject<PoolViewModel>(body3);
                ViewBag.gbp = value3.Info.rate;
            }


            var client4 = new HttpClient();
            var request4 = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://crypto-technical-analysis-indicator-apis-for-trading.p.rapidapi.com/volume?symbol=BTCUSDT&timeframe=1d"),
                Headers =
                    {
                        { "x-rapidapi-key", "d7f19d1bf5msh50a60de510327f9p1566d2jsn0cf89b447924" },
                        { "x-rapidapi-host", "crypto-technical-analysis-indicator-apis-for-trading.p.rapidapi.com" },
                    },
            };
            using (var response4 = await client4.SendAsync(request4))
            {
                response4.EnsureSuccessStatusCode();
                var body4 = await response4.Content.ReadAsStringAsync();
                var value4 = JsonConvert.DeserializeObject<PoolViewModel>(body4);
                ViewBag.btc = value4.volume.FirstOrDefault().close;
            }

            var client5 = new HttpClient();
            var request5 = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://crypto-technical-analysis-indicator-apis-for-trading.p.rapidapi.com/volume?symbol=ETHUSDT&timeframe=1m"),
                Headers =
                {
                    { "x-rapidapi-key", "d7f19d1bf5msh50a60de510327f9p1566d2jsn0cf89b447924" },
                    { "x-rapidapi-host", "crypto-technical-analysis-indicator-apis-for-trading.p.rapidapi.com" },
                },
            };
            using (var response5 = await client5.SendAsync(request5))
            {
                response5.EnsureSuccessStatusCode();
                var body5 = await response5.Content.ReadAsStringAsync();
                var value5 = JsonConvert.DeserializeObject<PoolViewModel>(body5);
                ViewBag.eth = value5.volume.FirstOrDefault().close;
            }

            var client6 = new HttpClient();
            var request6 = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://crypto-technical-analysis-indicator-apis-for-trading.p.rapidapi.com/volume?symbol=BNBUSDT&timeframe=1m"),
                Headers =
                    {
                        { "x-rapidapi-key", "d7f19d1bf5msh50a60de510327f9p1566d2jsn0cf89b447924" },
                        { "x-rapidapi-host", "crypto-technical-analysis-indicator-apis-for-trading.p.rapidapi.com" },
                    },
            };
            using (var response6 = await client6.SendAsync(request6))
            {
                response6.EnsureSuccessStatusCode();
                var body6 = await response6.Content.ReadAsStringAsync();
                var value6 = JsonConvert.DeserializeObject<PoolViewModel>(body6);
                ViewBag.bnb = value6.volume.FirstOrDefault().close;
            }

            ///////////////////////////////////////////////////////
            var client7 = new HttpClient();
            var request7 = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://weather-api138.p.rapidapi.com/weather?city_name=istanbul"),
                Headers =
            {
                { "x-rapidapi-key", "d7f19d1bf5msh50a60de510327f9p1566d2jsn0cf89b447924" },
                { "x-rapidapi-host", "weather-api138.p.rapidapi.com" },
            },
            };

            using (var response7 = await client7.SendAsync(request7))
            {
                response7.EnsureSuccessStatusCode();
                var json = await response7.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var weatherData = System.Text.Json.JsonSerializer.Deserialize<Rootobject>(json, options);
                int humidity = weatherData.main.humidity;

                // Rüzgar hızı
                double windSpeed = weatherData.wind.speed;
                int windDirectionDeg = weatherData.wind.deg;


                if (weatherData != null)
                {
                    double tempCelsius = weatherData.main.temp - 273.15;

                    ViewBag.TemperatureC = Math.Round(tempCelsius, 1);
                    ViewBag.CityName = weatherData.name;
                    ViewBag.Description = weatherData.weather?.FirstOrDefault()?.description;
                    ViewBag.Humidity = humidity;
                    ViewBag.WindSpeed = Math.Round(windSpeed, 2);
                    ViewBag.WindDirectionDeg = windDirectionDeg;
                }
            }
            ////////////////////////////////////////////////////////////////
            var client8 = new HttpClient();
            var request8 = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://imdb-top-100-movies.p.rapidapi.com/"),
                Headers =
                    {
                        { "x-rapidapi-key", "d7f19d1bf5msh50a60de510327f9p1566d2jsn0cf89b447924" },
                        { "x-rapidapi-host", "imdb-top-100-movies.p.rapidapi.com" },
                    },
            };

            List<Class1> top20Movies = new List<Class1>();

            using (var response8 = await client8.SendAsync(request8))
            {
                response8.EnsureSuccessStatusCode();
                var body8 = await response8.Content.ReadAsStringAsync();

                var allMovies = JsonConvert.DeserializeObject<List<Class1>>(body8);

                if (allMovies != null)
                {
                    top20Movies = allMovies.Take(20).ToList();
                }
            }

            /////////////////////////////////////////////////////////////////

            List<BookingViewModel.Article> newsArticles = new List<BookingViewModel.Article>();

            var client9 = new HttpClient();
            var request9 = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://google-news22.p.rapidapi.com/v2/topic-headlines?country=tr&language=tr&topic=Technology"),
                Headers =
                {
                    { "x-rapidapi-key", "d7f19d1bf5msh50a60de510327f9p1566d2jsn0cf89b447924" },
                    { "x-rapidapi-host", "google-news22.p.rapidapi.com" },
                },
            };

            try
            {
                using (var response9 = await client9.SendAsync(request9))
                {
                    response9.EnsureSuccessStatusCode();
                    var body9 = await response9.Content.ReadAsStringAsync();

                    // JSON yanıtını Rootobject modeline ayrıştır
                    var rootObject = JsonConvert.DeserializeObject<BookingViewModel.Root>(body9);

                    if (rootObject != null && rootObject.articles != null)
                    {
                        // İlk 10 haberi al
                        newsArticles = rootObject.articles.Take(10).ToList();
                    }
                }
            }
            catch (HttpRequestException e)
            {
                // API çağrısında bir hata olursa, Console'a yazdır
                Console.WriteLine($"Haber API çağrısında hata: {e.Message}");
                // Hata durumunda boş liste kullanılacak
            }


            return View(new HomePageViewModel
            {
                Hotels = new List<BookingViewModel.Result>(),
                PoolData = new PoolViewModel(),
                TopMovies = top20Movies,
                NewsArticles = newsArticles
            });
        }
    }
}
