namespace Espor_Turnuva_Yönetim_Platformu.Models.Enums
{
    public enum TournamentParticipationType
    {
        Team = 1,
        Individual = 2
    }

    public enum TournamentStatus
    {
        Draft = 1,
        Open = 2,
        InProgress = 3,
        Completed = 4,
        Cancelled = 5
    }

    public enum TournamentFormat
    {
        SingleElimination = 1,
        DoubleElimination = 2,
        RoundRobin = 3
    }

    public enum TournamentEntryStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3,
        Withdrawn = 4
    }

    public enum MatchStatus
    {
        Scheduled = 1,
        InProgress = 2,
        Completed = 3,
        Cancelled = 4
    }

    public enum TeamMemberRole
    {
        Captain = 1,
        Member = 2
    }
}