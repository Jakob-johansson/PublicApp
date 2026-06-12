namespace PublicApp.Services
{
    public class PluginService
    {
        private readonly HttpClient _httpClient;

        public PluginService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> ProcessPluginsAsync(string content, int visitorCount)
        {
            if (string.IsNullOrEmpty(content))
                return content;

            // Besöksräknare plugin
            content = content.Replace("[visitor-count]",
                $"<div class='badge bg-primary fs-6 p-2'>" +
                $"<i class='bi bi-eye me-2'></i>{visitorCount} besökare</div>");

            // Väder plugin
            if (content.Contains("[weather]"))
            {
                try
                {
                    var weather = await _httpClient.GetStringAsync("https://wttr.in/Gothenburg?format=%t+%C");
                    content = content.Replace("[weather]",
                        $"<div class='card border-0 bg-light p-3 d-inline-block'>" +
                        $"<i class='bi bi-cloud-sun me-2 text-warning'></i>Göteborg: {weather}</div>");
                }
                catch
                {
                    content = content.Replace("[weather]",
                        $"<div class='card border-0 bg-light p-3 d-inline-block'>" +
                        $"<i class='bi bi-cloud-sun me-2 text-warning'></i>Väder ej tillgängligt</div>");
                }
            }

            // Karta plugin
            content = content.Replace("[map]",
                $"<div class='ratio ratio-16x9 rounded-4 overflow-hidden shadow-sm'>" +
                $"<iframe src='https://www.openstreetmap.org/export/embed.html?bbox=11.9,57.6,12.1,57.8&layer=mapnik' " +
                $"style='border:0' loading='lazy'></iframe></div>");

            return content;
        }
    }
}