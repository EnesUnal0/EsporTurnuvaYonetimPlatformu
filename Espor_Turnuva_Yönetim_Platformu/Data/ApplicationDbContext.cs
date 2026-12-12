using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Espor_Turnuva_Yönetim_Platformu.Models;

namespace Espor_Turnuva_Yönetim_Platformu.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Game> Games { get; set; }

        public DbSet<Team> Teams { get; set; }

        public DbSet<TeamMember> TeamMembers { get; set; }

        public DbSet<Tournament> Tournaments { get; set; }

        public DbSet<TournamentEntry> TournamentEntries { get; set; }

        public DbSet<Match> Matches { get; set; }

        public DbSet<Announcement> Announcements { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Game
            builder.Entity<Game>()
                .HasIndex(g => g.Name)
                .IsUnique();

            // Team
            builder.Entity<Team>()
                .HasIndex(t => new { t.GameId, t.Name })
                .IsUnique();

            builder.Entity<Team>()
                .HasOne(t => t.Game)
                .WithMany(g => g.Teams)
                .HasForeignKey(t => t.GameId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Team>()
                .HasOne(t => t.CreatedByUser)
                .WithMany()
                .HasForeignKey(t => t.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // TeamMember
            builder.Entity<TeamMember>()
                .HasIndex(tm => new { tm.TeamId, tm.UserId })
                .IsUnique();

            builder.Entity<TeamMember>()
                .HasOne(tm => tm.Team)
                .WithMany(t => t.Members)
                .HasForeignKey(tm => tm.TeamId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<TeamMember>()
                .HasOne(tm => tm.User)
                .WithMany()
                .HasForeignKey(tm => tm.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Tournament
            builder.Entity<Tournament>()
                .HasOne(t => t.Game)
                .WithMany(g => g.Tournaments)
                .HasForeignKey(t => t.GameId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Tournament>()
                .HasOne(t => t.CreatedByUser)
                .WithMany()
                .HasForeignKey(t => t.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Tournament>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Tournaments_TeamSize",
                    "([ParticipationType] = 1 AND [MinTeamSize] IS NOT NULL AND [MaxTeamSize] IS NOT NULL AND [MinTeamSize] > 0 AND [MaxTeamSize] >= [MinTeamSize]) OR ([ParticipationType] = 2 AND [MinTeamSize] IS NULL AND [MaxTeamSize] IS NULL)"
                ));

            builder.Entity<Tournament>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Tournaments_MaxEntries",
                    "[MaxEntries] > 0"
                ));

            // TournamentEntry
            builder.Entity<TournamentEntry>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_TournamentEntries_OneParticipant",
                    "([TeamId] IS NOT NULL AND [UserId] IS NULL) OR ([TeamId] IS NULL AND [UserId] IS NOT NULL)"
                ));

            builder.Entity<TournamentEntry>()
                .HasOne(e => e.Tournament)
                .WithMany(t => t.Entries)
                .HasForeignKey(e => e.TournamentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TournamentEntry>()
                .HasOne(e => e.Team)
                .WithMany(t => t.TournamentEntries)
                .HasForeignKey(e => e.TeamId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TournamentEntry>()
                .HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TournamentEntry>()
                .HasOne(e => e.ReviewedByUser)
                .WithMany()
                .HasForeignKey(e => e.ReviewedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TournamentEntry>()
                .HasIndex(e => new { e.TournamentId, e.TeamId })
                .IsUnique()
                .HasFilter("[TeamId] IS NOT NULL");

            builder.Entity<TournamentEntry>()
                .HasIndex(e => new { e.TournamentId, e.UserId })
                .IsUnique()
                .HasFilter("[UserId] IS NOT NULL");

            // Match
            builder.Entity<Match>()
                .HasOne(m => m.Tournament)
                .WithMany(t => t.Matches)
                .HasForeignKey(m => m.TournamentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Match>()
                .HasOne(m => m.ParticipantAEntry)
                .WithMany()
                .HasForeignKey(m => m.ParticipantAEntryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Match>()
                .HasOne(m => m.ParticipantBEntry)
                .WithMany()
                .HasForeignKey(m => m.ParticipantBEntryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Match>()
                .HasOne(m => m.WinnerEntry)
                .WithMany()
                .HasForeignKey(m => m.WinnerEntryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Match>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Matches_DifferentParticipants",
                    "[ParticipantAEntryId] <> [ParticipantBEntryId]"
                ));

            builder.Entity<Match>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Matches_NonNegativeScores",
                    "[TeamAScore] >= 0 AND [TeamBScore] >= 0"
                ));

            builder.Entity<Match>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Matches_WinnerMustBeParticipant",
                    "[WinnerEntryId] IS NULL OR [WinnerEntryId] = [ParticipantAEntryId] OR [WinnerEntryId] = [ParticipantBEntryId]"
                ));

            // Announcement
            builder.Entity<Announcement>()
                .HasOne(a => a.AuthorUser)
                .WithMany()
                .HasForeignKey(a => a.AuthorUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Announcement>()
                .HasOne(a => a.Tournament)
                .WithMany(t => t.Announcements)
                .HasForeignKey(a => a.TournamentId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}