using Microsoft.AspNetCore.Identity;

namespace Espor_Turnuva_Yönetim_Platformu.Data.Seed
{
    // Sunum ve ekran görüntüsü için örnek veri ekler.
    // Yalnızca Demo:Password ayarı girilmişse çalışır.
    // Şifre kodda değil, User Secrets içinde tutulur.
    // Bu dosya temel paketi, DemoDataSeeder.Extra.cs ek turnuvaları ekler.
    public static partial class DemoDataSeeder
    {
        private static readonly string[] TeamNames =
        {
            "Kızıl Şahinler", "Toros Kartalları", "Gece Vardiyası", "Isparta Gülü",
            "Mavi Ekran", "Son Saniye", "Kuzey Rüzgarı", "Çelik Yumruk"
        };

        private static readonly string[] FirstNames =
        {
            "Ada", "Bora", "Cem", "Defne", "Ege", "Funda",
            "Gökçe", "Hakan", "Irmak", "Kaan", "Lale", "Mert"
        };

        private static readonly string[] LastNames =
        {
            "Aydın", "Bulut", "Çınar", "Demirci", "Erdem", "Güneş", "Kaplan", "Yalçın"
        };

        public static async Task SeedAsync(
            IServiceProvider services, IConfiguration configuration)
        {
            var password = configuration["Demo:Password"];

            if (string.IsNullOrWhiteSpace(password))
                return;

            var context = services.GetRequiredService<ApplicationDbContext>();

            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var admin = (await userManager.GetUsersInRoleAsync("Admin")).FirstOrDefault();

            if (admin == null)
                return;

            // Temel paket: yalnızca hiç takım ve turnuva yoksa
            if (!await context.Tournaments.AnyAsync() && !await context.Teams.AnyAsync())
            {
                await AddBasePackageAsync(context, userManager, admin, password);
            }

            // Ek paket: daha önce eklenmediyse
            await AddExtraPackageAsync(context, userManager, admin, password);
        }

        private static async Task AddBasePackageAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ApplicationUser admin,
            string password)
        {
            var game = await GetGameAsync(context, "Rocket League",
                "3 kişilik takımlarla oynanan araçlı futbol oyunu.");

            await GetGameAsync(context, "Valorant",
                "5 kişilik takımlarla oynanan taktiksel nişancı oyunu.");

            await GetGameAsync(context, "Counter-Strike 2",
                "5 kişilik takımlarla oynanan rekabetçi nişancı oyunu.");

            var teams = await AddTeamsAsync(context, userManager, game, password);

            AddTournaments(context, game, admin, teams);
            await context.SaveChangesAsync();
        }

        private static async Task<Game> GetGameAsync(
            ApplicationDbContext context, string name, string description)
        {
            var game = await context.Games.FirstOrDefaultAsync(g => g.Name == name);

            if (game == null)
            {
                game = new Game { Name = name, Description = description };
                context.Games.Add(game);
                await context.SaveChangesAsync();
            }

            return game;
        }

        // 8 takım, her takımda 3 oyuncu.
        // Hesaplar: oyuncu1@demo.local ... oyuncu24@demo.local
        // Kaptanlar: 1, 4, 7, 10, 13, 16, 19, 22
        private static async Task<List<Team>> AddTeamsAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            Game game,
            string password)
        {
            var teams = new List<Team>();
            int number = 0;

            foreach (var teamName in TeamNames)
            {
                var team = new Team
                {
                    Name = teamName,
                    Tag = string.Concat(teamName.Split(' ').Select(w => w[0])),
                    GameId = game.Id
                };

                for (int i = 0; i < 3; i++)
                {
                    number++;
                    var user = await GetUserAsync(userManager, number, password);

                    if (i == 0)
                    {
                        team.CreatedByUserId = user.Id;
                    }

                    team.Members.Add(new TeamMember
                    {
                        UserId = user.Id,
                        Role = i == 0 ? TeamMemberRole.Captain : TeamMemberRole.Member
                    });
                }

                context.Teams.Add(team);
                teams.Add(team);
            }

            await context.SaveChangesAsync();

            return teams;
        }

        private static async Task<ApplicationUser> GetUserAsync(
            UserManager<ApplicationUser> userManager, int number, string password)
        {
            var email = $"oyuncu{number}@demo.local";
            var user = await userManager.FindByEmailAsync(email);

            if (user != null)
                return user;

            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = FirstNames[number % FirstNames.Length] + " "
                    + LastNames[(number + (number - 1) / 24) % LastNames.Length]
            };

            var result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    "Demo kullanıcısı oluşturulamadı: " +
                    string.Join(" ", result.Errors.Select(e => e.Description)));
            }

            await userManager.AddToRoleAsync(user, "User");

            return user;
        }

        private static void AddTournaments(
            ApplicationDbContext context, Game game, ApplicationUser admin, List<Team> teams)
        {
            var today = TurkeyTime.Now.Date;

            // 1) Devam eden turnuva: ilk yarı final oynandı, ikincisi bekliyor
            var running = NewTournament("Kış Kupası", game, admin, 4,
                today.AddDays(-1).AddHours(20), TournamentStatus.InProgress);

            var entries = teams.Take(4)
                .Select(t => NewEntry(t, TournamentEntryStatus.Approved, admin))
                .ToList();

            foreach (var entry in entries)
            {
                running.Entries.Add(entry);
            }

            running.Matches.Add(new Match
            {
                ParticipantAEntry = entries[0],
                ParticipantBEntry = entries[1],
                WinnerEntry = entries[0],
                TeamAScore = 3,
                TeamBScore = 1,
                Round = 1,
                ScheduledAt = today.AddDays(-1).AddHours(20),
                Status = MatchStatus.Completed
            });

            running.Matches.Add(new Match
            {
                ParticipantAEntry = entries[2],
                ParticipantBEntry = entries[3],
                Round = 1,
                ScheduledAt = today.AddDays(1).AddHours(20),
                Status = MatchStatus.Scheduled
            });

            // 2) Başvuruya açık turnuva: 6 onaylı, 2 bekleyen başvuru.
            // Sunumda onaylama ve turnuvayı başlatma canlı gösterilebilir.
            var open = NewTournament("Bahar Ligi Elemeleri", game, admin, 8,
                today.AddDays(10).AddHours(19), TournamentStatus.Open);

            for (int i = 0; i < teams.Count; i++)
            {
                open.Entries.Add(NewEntry(teams[i],
                    i < 6 ? TournamentEntryStatus.Approved : TournamentEntryStatus.Pending,
                    admin));
            }

            context.Tournaments.AddRange(running, open);

            context.Announcements.AddRange(
                new Announcement
                {
                    Title = "Kış Kupası yarı finalleri başladı",
                    Content = "İlk yarı final tamamlandı. İkinci yarı final yarın saat 20.00'de oynanacak.",
                    AuthorUserId = admin.Id,
                    Tournament = running,
                    IsPublished = true
                },
                new Announcement
                {
                    Title = "Bahar Ligi Elemeleri başvuruları açıldı",
                    Content = "3 kişilik kadronuzu kurun ve turnuva sayfasından başvurunuzu gönderin.",
                    AuthorUserId = admin.Id,
                    Tournament = open,
                    IsPublished = true
                });
        }

        private static Tournament NewTournament(
            string name, Game game, ApplicationUser admin,
            int maxEntries, DateTime startAt, TournamentStatus status)
        {
            return new Tournament
            {
                Name = name,
                GameId = game.Id,
                CreatedByUserId = admin.Id,
                Description = "Maçlar 5 oyun üzerinden oynanır. 3 oyun kazanan takım tur atlar.\n"
                    + "Takımlar maç saatinden 15 dakika önce hazır olmalıdır.",
                ParticipationType = TournamentParticipationType.Team,
                Format = TournamentFormat.SingleElimination,
                MinTeamSize = 3,
                MaxTeamSize = 4,
                MaxEntries = maxEntries,
                StartAt = startAt,
                Status = status
            };
        }

        private static TournamentEntry NewEntry(
            Team team, TournamentEntryStatus status, ApplicationUser admin)
        {
            bool reviewed = status != TournamentEntryStatus.Pending;

            return new TournamentEntry
            {
                TeamId = team.Id,
                Status = status,
                ReviewedByUserId = reviewed ? admin.Id : null,
                ReviewedAt = reviewed ? DateTime.UtcNow : null
            };
        }
    }
}
