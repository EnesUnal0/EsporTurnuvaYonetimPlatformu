using Microsoft.AspNetCore.Identity;

namespace Espor_Turnuva_Yönetim_Platformu.Data.Seed
{
    // Sitenin dolu görünmesi için ek örnek veri:
    // 3 oyun, 24 takım, 8 turnuva (3 biten, 2 devam eden, 2 açık, 1 iptal) ve duyurular.
    // Mevcut kayıtlara dokunmaz, yalnızca yenilerini ekler.
    public static partial class DemoDataSeeder
    {
        private const int ExtraPlayerCount = 40;
        private const int ExtraTeamSize = 5;

        private static readonly List<string> ValorantTeams = new()
        {
            "Gölge Birliği", "Neon Kurtlar", "Sessiz Adım", "Duman Perdesi",
            "Kör Nokta", "Ateş Hattı", "Buz Kıran", "Yedinci Kat"
        };

        private static readonly List<string> CounterStrikeTeams = new()
        {
            "Demir Kale", "Kum Fırtınası", "Tam İsabet", "Eko Raunt",
            "Beşinci Adam", "Göller Bölgesi", "Davraz Zirvesi", "Kırmızı Alarm"
        };

        private static readonly List<string> LeagueTeams = new()
        {
            "Orman Bekçileri", "Üst Koridor", "Eğirdir Akıncıları", "Taş Duvar",
            "Gümüş Pençe", "Yıldız Tozu", "Fırtına Kampı", "Nehir Muhafızları"
        };

        private static async Task AddExtraPackageAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ApplicationUser admin,
            string password)
        {
            // Bu takımlardan biri bile varsa paket daha önce eklenmiştir
            var allNames = ValorantTeams
                .Concat(CounterStrikeTeams)
                .Concat(LeagueTeams)
                .ToList();

            if (await context.Teams.AnyAsync(t => allNames.Contains(t.Name)))
                return;

            // Yarıda hata olursa hiçbir kayıt eklenmemiş sayılır
            await using var transaction = await context.Database.BeginTransactionAsync();

            var valorant = await GetGameAsync(context, "Valorant",
                "5 kişilik takımlarla oynanan taktiksel nişancı oyunu.");

            var counterStrike = await GetGameAsync(context, "Counter-Strike 2",
                "5 kişilik takımlarla oynanan rekabetçi nişancı oyunu.");

            var league = await GetGameAsync(context, "League of Legends",
                "5 kişilik takımlarla oynanan strateji ve arena oyunu.");

            await AddCoversAsync(context);

            // Oyuncular: oyuncu1@demo.local ... oyuncu40@demo.local
            var players = new List<ApplicationUser>();

            for (int number = 1; number <= ExtraPlayerCount; number++)
            {
                players.Add(await GetUserAsync(userManager, number, password));
            }

            // Kaydırma değeri farklı olduğu için her oyunda kadrolar farklıdır
            var vTeams = await AddExtraTeamsAsync(context, valorant, ValorantTeams, players, 0);
            var cTeams = await AddExtraTeamsAsync(context, counterStrike, CounterStrikeTeams, players, 2);
            var lTeams = await AddExtraTeamsAsync(context, league, LeagueTeams, players, 4);

            var today = TurkeyTime.Now.Date;

            // ---------- BİTEN TURNUVALAR (eskiden yeniye) ----------

            var opening = await AddExtraTournamentAsync(context, admin, valorant,
                "Valorant Açılış Kupası", 4, today.AddDays(-60).AddHours(20),
                TournamentStatus.Completed, vTeams.Skip(4).ToList(), 0);

            await PlayMatchesAsync(context, opening, 3, null);

            var autumnLeague = await AddExtraTournamentAsync(context, admin, league,
                "LoL Sonbahar Kupası", 8, today.AddDays(-42).AddHours(19),
                TournamentStatus.Completed, lTeams, 0);

            var leagueChampion = await PlayMatchesAsync(context, autumnLeague, 7, null);

            var autumnCs = await AddExtraTournamentAsync(context, admin, counterStrike,
                "CS2 Güz Şampiyonası", 8, today.AddDays(-25).AddHours(20),
                TournamentStatus.Completed, Enumerable.Reverse(cTeams).ToList(), 0);

            var csChampion = await PlayMatchesAsync(context, autumnCs, 7, null);

            // ---------- DEVAM EDENLER ----------

            // Çeyrek finaller ve ilk yarı final bitti
            var valorantLeague = await AddExtraTournamentAsync(context, admin, valorant,
                "Valorant Gece Kupası", 8, today.AddDays(-7).AddHours(21),
                TournamentStatus.InProgress, vTeams, 0);

            await PlayMatchesAsync(context, valorantLeague, 5, today.AddDays(7).AddHours(21));

            // İki çeyrek final bitti, ikisi bekliyor
            var campus = await AddExtraTournamentAsync(context, admin, counterStrike,
                "CS2 Kampüs Kupası", 8, today.AddDays(-3).AddHours(20),
                TournamentStatus.InProgress, cTeams, 0);

            await PlayMatchesAsync(context, campus, 2, today.AddDays(9).AddHours(20));

            // ---------- BAŞVURUYA AÇIK OLANLAR ----------

            var springLeague = await AddExtraTournamentAsync(context, admin, league,
                "LoL Bahar Kupası", 8, today.AddDays(24).AddHours(19),
                TournamentStatus.Open, lTeams.Take(7).ToList(), 2);

            var rookie = await AddExtraTournamentAsync(context, admin, valorant,
                "Valorant Çaylaklar Turnuvası", 16, today.AddDays(32).AddHours(18),
                TournamentStatus.Open, vTeams.Take(6).ToList(), 1);

            // ---------- İPTAL EDİLEN ----------

            var weekend = await AddExtraTournamentAsync(context, admin, counterStrike,
                "CS2 Hafta Sonu Kupası", 8, today.AddDays(-12).AddHours(15),
                TournamentStatus.Cancelled, cTeams.Take(2).ToList(), 0);

            // ---------- DUYURULAR ----------

            var leagueWinner = lTeams.First(t => t.Id == leagueChampion!.TeamId).Name;
            var csWinner = cTeams.First(t => t.Id == csChampion!.TeamId).Name;

            context.Announcements.AddRange(
                NewAnnouncement(admin, autumnLeague, 35,
                    $"LoL Sonbahar Kupası'nı {leagueWinner} kazandı",
                    "Yedi maçlık turnuva finalle sona erdi. Katılan bütün takımlara teşekkür ederiz."),
                NewAnnouncement(admin, autumnCs, 18,
                    $"CS2 Güz Şampiyonası'nda kupa {csWinner} takımının",
                    "Final 3 oyun kazanan takımın üstünlüğüyle bitti. Bütün sonuçlar turnuva ağacında."),
                NewAnnouncement(admin, weekend, 13,
                    "CS2 Hafta Sonu Kupası iptal edildi",
                    "Yeterli başvuru olmadığı için turnuva yapılmayacak. Takımlar CS2 Kampüs Kupası'na katılabilir."),
                NewAnnouncement(admin, null, 6,
                    "Maç günü kuralları",
                    "Takımlar maç saatinden 15 dakika önce hazır olmalıdır. "
                    + "15 dakika geciken takım maçı kaybetmiş sayılır."),
                NewAnnouncement(admin, valorantLeague, 2,
                    "Valorant Gece Kupası'nda ilk finalist belli oldu",
                    "İkinci yarı finalin ardından final maçının tarihi duyurulacak."),
                NewAnnouncement(admin, springLeague, 1,
                    "LoL Bahar Kupası başvuruları açıldı",
                    "5 kişilik kadrosunu tamamlayan takım kaptanları turnuva sayfasından başvurabilir."),
                NewAnnouncement(admin, rookie, 0,
                    "Valorant Çaylaklar Turnuvası'na 16 takım alınacak",
                    "İlk turnuvasına çıkacak takımları bekliyoruz. Kadroda en az 5 oyuncu olmalıdır."));

            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        // Görseli olmayan oyunlara hazır kapak verir. Yüklenmiş görseli değiştirmez.
        private static async Task AddCoversAsync(ApplicationDbContext context)
        {
            var covers = new Dictionary<string, string>
            {
                ["Rocket League"] = "/images/games/araba-futbolu.svg",
                ["Valorant"] = "/images/games/taktik.svg",
                ["Counter-Strike 2"] = "/images/games/nisanci.svg",
                ["League of Legends"] = "/images/games/arena.svg"
            };

            foreach (var game in await context.Games.ToListAsync())
            {
                if (string.IsNullOrEmpty(game.ImageUrl)
                    && covers.TryGetValue(game.Name, out var cover))
                {
                    game.ImageUrl = cover;
                }
            }

            await context.SaveChangesAsync();
        }

        private static async Task<List<Team>> AddExtraTeamsAsync(
            ApplicationDbContext context, Game game,
            List<string> names, List<ApplicationUser> players, int shift)
        {
            var teams = new List<Team>();

            for (int t = 0; t < names.Count; t++)
            {
                var team = new Team
                {
                    Name = names[t],
                    Tag = string.Concat(names[t].Split(' ').Select(w => w[0])),
                    GameId = game.Id
                };

                for (int i = 0; i < ExtraTeamSize; i++)
                {
                    var player = players[(t * ExtraTeamSize + i + shift) % players.Count];

                    // İlk oyuncu kaptandır
                    if (i == 0)
                    {
                        team.CreatedByUserId = player.Id;
                    }

                    team.Members.Add(new TeamMember
                    {
                        UserId = player.Id,
                        Role = i == 0 ? TeamMemberRole.Captain : TeamMemberRole.Member
                    });
                }

                teams.Add(team);
            }

            context.Teams.AddRange(teams);
            await context.SaveChangesAsync();

            return teams;
        }

        // Listenin sonundaki pendingCount takımın başvurusu "Bekliyor" kalır
        private static async Task<Tournament> AddExtraTournamentAsync(
            ApplicationDbContext context, ApplicationUser admin, Game game,
            string name, int maxEntries, DateTime startAt,
            TournamentStatus status, List<Team> teams, int pendingCount)
        {
            var tournament = NewTournament(name, game, admin, maxEntries, startAt, status);

            tournament.MinTeamSize = 5;
            tournament.MaxTeamSize = 7;
            tournament.Description =
                "Maçları 2 oyun kazanan takım alır. Final 3 oyun kazanana kadar sürer.\n"
                + "Takımlar maç saatinden 15 dakika önce hazır olmalıdır.";

            // Geçmiş turnuvaların başvuruları da geçmişte yapılmış görünsün
            if (startAt < TurkeyTime.Now)
            {
                tournament.CreatedAt = startAt.AddDays(-14);
            }

            for (int i = 0; i < teams.Count; i++)
            {
                bool pending = i >= teams.Count - pendingCount;

                var entry = NewEntry(teams[i],
                    pending ? TournamentEntryStatus.Pending : TournamentEntryStatus.Approved,
                    admin);

                if (startAt < TurkeyTime.Now)
                {
                    entry.AppliedAt = startAt.AddDays(-10);
                    entry.ReviewedAt = startAt.AddDays(-9);
                }

                tournament.Entries.Add(entry);
            }

            context.Tournaments.Add(tournament);
            await context.SaveChangesAsync();

            return tournament;
        }

        // Turnuva ağacını ilk turdan başlayarak kurar.
        // İlk completedCount maç oynanmış, sıradakiler nextMatchAt tarihine planlanmış olur.
        // Turnuva bittiyse şampiyonu, bitmediyse null döndürür.
        private static async Task<TournamentEntry?> PlayMatchesAsync(
            ApplicationDbContext context, Tournament tournament,
            int completedCount, DateTime? nextMatchAt)
        {
            var remaining = tournament.Entries.OrderBy(e => e.Id).ToList();
            var playedAt = tournament.StartAt;
            int played = 0;
            int round = 1;

            while (remaining.Count > 1)
            {
                var winners = new List<TournamentEntry>();
                int winningScore = remaining.Count == 2 ? 3 : 2;

                for (int i = 0; i + 1 < remaining.Count; i += 2)
                {
                    var match = new Match
                    {
                        TournamentId = tournament.Id,
                        ParticipantAEntryId = remaining[i].Id,
                        ParticipantBEntryId = remaining[i + 1].Id,
                        Round = round
                    };

                    if (played < completedCount)
                    {
                        // Her üç maçtan birini ikinci takım kazanır
                        bool firstTeamWon = played % 3 != 1;
                        int losingScore = played % 2;
                        var winner = firstTeamWon ? remaining[i] : remaining[i + 1];

                        match.TeamAScore = firstTeamWon ? winningScore : losingScore;
                        match.TeamBScore = firstTeamWon ? losingScore : winningScore;
                        match.WinnerEntryId = winner.Id;
                        match.Status = MatchStatus.Completed;
                        match.ScheduledAt = playedAt;

                        winners.Add(winner);
                        playedAt = playedAt.AddDays(1);
                        played++;
                    }
                    else
                    {
                        match.ScheduledAt = nextMatchAt;
                        nextMatchAt = nextMatchAt?.AddDays(1);
                    }

                    // Tek tek kaydediyoruz: ağaç ve sonuçlar maç Id'sine göre sıralanır
                    context.Matches.Add(match);
                    await context.SaveChangesAsync();
                }

                // Turda oynanmamış maç varsa sonraki tur henüz oluşmaz
                if (winners.Count < remaining.Count / 2)
                    return null;

                remaining = winners;
                round++;
            }

            return remaining[0];
        }

        private static Announcement NewAnnouncement(
            ApplicationUser admin, Tournament? tournament,
            int daysAgo, string title, string content)
        {
            return new Announcement
            {
                Title = title,
                Content = content,
                AuthorUserId = admin.Id,
                TournamentId = tournament?.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-daysAgo),
                IsPublished = true
            };
        }
    }
}
