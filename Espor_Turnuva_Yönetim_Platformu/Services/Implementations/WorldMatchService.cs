using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Memory;

namespace Espor_Turnuva_Yönetim_Platformu.Services.Implementations
{
    // Dış API kullanımı: https://developers.pandascore.co
    // Bu maçlar veritabanına kaydedilmez, yalnızca kısa süre bellekte tutulur.
    // Kendi turnuvalarımızla ilgisi yoktur, onları MatchService yönetir.
    public class WorldMatchService : IWorldMatchService
    {
        private const int PageSize = 15;
        private const int MaxPage = 10;

        private static readonly Dictionary<string, string> Games = new()
        {
            ["csgo"] = "Counter-Strike 2",
            ["valorant"] = "Valorant",
            ["lol"] = "League of Legends",
            ["dota2"] = "Dota 2",
            ["rl"] = "Rocket League",
            ["r6siege"] = "Rainbow Six Siege"
        };

        private static readonly Dictionary<string, string> Tabs = new()
        {
            ["running"] = "Canlı",
            ["upcoming"] = "Yaklaşan",
            ["past"] = "Sonuçlar"
        };

        private readonly HttpClient _http;
        private readonly IMemoryCache _cache;
        private readonly IConfiguration _configuration;
        private readonly ILogger<WorldMatchService> _logger;

        public WorldMatchService(
            HttpClient http,
            IMemoryCache cache,
            IConfiguration configuration,
            ILogger<WorldMatchService> logger)
        {
            _http = http;
            _cache = cache;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<WorldMatchListViewModel> GetListAsync(
            string? game, string? tab, int page)
        {
            // Adresten gelen değer listede yoksa varsayılanı kullan.
            // Böylece kullanıcı API'ye istediği adresi çağırtamaz.
            if (game == null || !Games.ContainsKey(game))
                game = "csgo";

            if (tab == null || !Tabs.ContainsKey(tab))
                tab = "upcoming";

            page = Math.Clamp(page, 1, MaxPage);

            var model = new WorldMatchListViewModel
            {
                Game = game,
                Tab = tab,
                Games = Games,
                Tabs = Tabs
            };

            // Anahtar kodda değil, User Secrets içinde durur
            var token = _configuration["PandaScore:Token"];

            if (string.IsNullOrWhiteSpace(token))
            {
                model.ErrorMessage = "Bu bölüm henüz ayarlanmadı (PandaScore:Token ayarı eksik).";
                return model;
            }

            var cacheKey = $"world-{game}-{tab}-{page}";

            // Aynı liste yakın zamanda istendiyse API'ye tekrar gitme.
            // Ücretsiz planın saatlik istek sınırı böyle korunur.
            if (_cache.TryGetValue(cacheKey, out PagedResult<WorldMatchViewModel>? cached)
                && cached != null)
            {
                model.Result = cached;
                return model;
            }

            try
            {
                model.Result = await LoadAsync(game, tab, page, token);

                var duration = tab == "running"
                    ? TimeSpan.FromMinutes(1)
                    : TimeSpan.FromMinutes(5);

                _cache.Set(cacheKey, model.Result, duration);
            }
            catch (HttpRequestException ex) when (
                ex.StatusCode == HttpStatusCode.Unauthorized
                || ex.StatusCode == HttpStatusCode.Forbidden)
            {
                _logger.LogWarning(ex, "PandaScore anahtarı kabul edilmedi.");
                model.ErrorMessage = "Maç servisi anahtarı kabul etmedi. PandaScore:Token ayarını kontrol edin.";
            }
            catch (Exception ex) when (
                ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                // Dış servis çalışmasa da sitemizin geri kalanı çalışmaya devam eder
                _logger.LogWarning(ex, "PandaScore maçları alınamadı.");
                model.ErrorMessage = "Maçlar şu an alınamadı. Birkaç dakika sonra yeniden deneyin.";
            }

            return model;
        }

        private async Task<PagedResult<WorldMatchViewModel>> LoadAsync(
            string game, string tab, int page, string token)
        {
            var url = $"{game}/matches/{tab}?page={page}&per_page={PageSize}";

            url += tab == "past"
                ? "&filter[status]=finished&sort=-begin_at"
                : "&sort=begin_at";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var response = await _http.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var matches = await response.Content.ReadFromJsonAsync<List<ApiMatch>>()
                ?? new List<ApiMatch>();

            // Toplam kayıt sayısı cevabın başlığında gelir
            int totalCount = matches.Count;

            if (response.Headers.TryGetValues("X-Total", out var values)
                && int.TryParse(values.FirstOrDefault(), out int total))
            {
                totalCount = total;
            }

            int totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);

            return new PagedResult<WorldMatchViewModel>
            {
                Items = matches.Select(ToViewModel).ToList(),
                Page = page,
                TotalCount = totalCount,
                TotalPages = Math.Clamp(totalPages, 1, MaxPage)
            };
        }

        private static WorldMatchViewModel ToViewModel(ApiMatch match)
        {
            var teamA = match.Opponents?.ElementAtOrDefault(0)?.Opponent;
            var teamB = match.Opponents?.ElementAtOrDefault(1)?.Opponent;
            bool hasScore = match.Status == "running" || match.Status == "finished";

            var stream = match.Streams?
                .OrderByDescending(s => s.Main)
                .Select(s => s.RawUrl)
                .FirstOrDefault(IsHttps);

            return new WorldMatchViewModel
            {
                LeagueName = match.League?.Name ?? string.Empty,
                StageName = match.Tournament?.Name ?? string.Empty,
                TeamAName = teamA?.Name ?? "Belli değil",
                TeamALogo = IsHttps(teamA?.ImageUrl) ? teamA?.ImageUrl : null,
                TeamBName = teamB?.Name ?? "Belli değil",
                TeamBLogo = IsHttps(teamB?.ImageUrl) ? teamB?.ImageUrl : null,
                ScoreA = hasScore ? FindScore(match, teamA) : null,
                ScoreB = hasScore ? FindScore(match, teamB) : null,
                BeginAt = match.BeginAt == null
                    ? null
                    : TurkeyTime.FromUtc(match.BeginAt.Value.UtcDateTime),
                StreamUrl = match.Status == "running" ? stream : null
            };
        }

        private static int? FindScore(ApiMatch match, ApiTeam? team)
        {
            return team == null
                ? null
                : match.Results?.FirstOrDefault(r => r.TeamId == team.Id)?.Score;
        }

        // Dışarıdan gelen adreslerde yalnızca https kabul et
        private static bool IsHttps(string? url)
        {
            return url != null
                && url.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
        }

        // ---------- PandaScore JSON'unun kullandığımız alanları ----------

        private class ApiMatch
        {
            [JsonPropertyName("status")]
            public string? Status { get; set; }

            [JsonPropertyName("begin_at")]
            public DateTimeOffset? BeginAt { get; set; }

            [JsonPropertyName("league")]
            public ApiName? League { get; set; }

            [JsonPropertyName("tournament")]
            public ApiName? Tournament { get; set; }

            [JsonPropertyName("opponents")]
            public List<ApiOpponent>? Opponents { get; set; }

            [JsonPropertyName("results")]
            public List<ApiResult>? Results { get; set; }

            [JsonPropertyName("streams_list")]
            public List<ApiStream>? Streams { get; set; }
        }

        private class ApiName
        {
            [JsonPropertyName("name")]
            public string? Name { get; set; }
        }

        private class ApiOpponent
        {
            [JsonPropertyName("opponent")]
            public ApiTeam? Opponent { get; set; }
        }

        private class ApiTeam
        {
            [JsonPropertyName("id")]
            public int? Id { get; set; }

            [JsonPropertyName("name")]
            public string? Name { get; set; }

            [JsonPropertyName("image_url")]
            public string? ImageUrl { get; set; }
        }

        private class ApiResult
        {
            [JsonPropertyName("team_id")]
            public int? TeamId { get; set; }

            [JsonPropertyName("score")]
            public int? Score { get; set; }
        }

        private class ApiStream
        {
            [JsonPropertyName("main")]
            public bool? Main { get; set; }

            [JsonPropertyName("raw_url")]
            public string? RawUrl { get; set; }
        }
    }
}
