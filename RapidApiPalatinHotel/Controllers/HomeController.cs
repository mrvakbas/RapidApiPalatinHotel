using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RapidApiPalatinHotel.Models;
using RapidApiPalatinHotel.Services;
using System.Text.Json;
using static RapidApiPalatinHotel.Models.BookingViewModel;

namespace RapidApiPalatinHotel.Controllers
{
    public class HomeController : Controller
    {
        private readonly GeminiService _geminiService;

        public HomeController(GeminiService geminiService)
        {
            _geminiService = geminiService;
        }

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

                if (weatherData != null)
                {
                    double tempCelsius = weatherData.main.temp - 273.15;

                    ViewBag.TemperatureC = Math.Round(tempCelsius, 1);
                    ViewBag.CityName = weatherData.name;
                    ViewBag.Description = weatherData.weather?.FirstOrDefault()?.description;
                }
            }

            return View(new HomePageViewModel
            {
                Hotels = new List<BookingViewModel.Result>(),
                PoolData = new PoolViewModel()
            });
        }


        [HttpPost]
        public async Task<IActionResult> Index(string checkin_date, string checkout_date, double adults, int children)
        {
            var vm = new HomePageViewModel();

            if (!string.IsNullOrWhiteSpace(checkin_date) &&
                !string.IsNullOrWhiteSpace(checkout_date))
            {
                if (DateTime.TryParse(checkin_date, out var checkin) &&
                    DateTime.TryParse(checkout_date, out var checkout) &&
                    checkout > checkin)
                {
                    string ci = checkin.ToString("yyyy-MM-dd");
                    string co = checkout.ToString("yyyy-MM-dd");

                    string childrenAgesParam = children > 0
                        ? "&children_ages=" + string.Join(",", Enumerable.Repeat("5", children))
                        : "";

                    string url =
                        $"https://booking-com.p.rapidapi.com/v1/hotels/search?" +
                        $"adults_number={adults}" +
                        $"&children_number={children}" +
                        $"{childrenAgesParam}" +
                        $"&units=metric&page_number=0" +
                        $"&checkin_date={ci}&checkout_date={co}" +
                        $"&categories_filter_ids=class%3A%3A2%2Cclass%3A%3A4%2Cfree_cancellation%3A%3A1" +
                        $"&dest_type=city&dest_id=-2738851" +
                        $"&order_by=popularity&include_adjacency=true&room_number=1" +
                        $"&filter_by_currency=EUR&locale=tr";

                    var client = new HttpClient();
                    var request = new HttpRequestMessage(HttpMethod.Get, url);
                    request.Headers.Add("x-rapidapi-key", "d7f19d1bf5msh50a60de510327f9p1566d2jsn0cf89b447924");
                    request.Headers.Add("x-rapidapi-host", "booking-com.p.rapidapi.com");

                    var response = await client.SendAsync(request);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        var root = JsonConvert.DeserializeObject<Root>(json);

                        vm.Hotels = root?.result ?? new List<BookingViewModel.Result>();
                    }

                }
            }

            vm.PoolData = new PoolViewModel();

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> OtelDetail(int id)
        {
            var hm = new HotelDetailViewModel();
            var client = new HttpClient();

            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri($"https://booking-com.p.rapidapi.com/v1/hotels/data?hotel_id={id}&locale=tr"),
                Headers =
                        {
                            { "x-rapidapi-key", "d7f19d1bf5msh50a60de510327f9p1566d2jsn0cf89b447924" },
                            { "x-rapidapi-host", "booking-com.p.rapidapi.com" },
                        },
            };

            using (var response = await client.SendAsync(request))
            {
                if (response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync();
                    hm = JsonConvert.DeserializeObject<HotelDetailViewModel>(body);
                }
            }
            return View(hm);
        }


        [HttpPost]
        public async Task<IActionResult> GetItinerary([FromBody] string city)
        {
            var output = await _geminiService.GenerateItineraryAsync(city, 3);
            return Content(output, "application/json");
        }

        [HttpGet]
        public async Task<IActionResult> GetFoodSuggestion()
        {
            var output = await _geminiService.GenerateFoodSuggestionAsync();

            if (string.IsNullOrEmpty(output))
                return BadRequest();

            return Content(output, "application/json");
        }

    }
}