using MauiAppTempoAgora.Models;
using Newtonsoft.Json.Linq;


namespace MauiAppTempoAgora.Services
{
    public class DataService
    {
        public static async Task<Tempo?> GetPrevisao(string cidade)
        {
            Tempo t = null;

            string chave = "60a69e39e5ee00c4bcca0193cb84a1b0";
            string url = $"https://api.openweathermap.org/data/2.5/weather?" +
                         $"q={cidade}" +
                         $"&units=metric&appid={chave}";

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage resp = await client.GetAsync(url);
            }

                return t;
        }
    }
}
