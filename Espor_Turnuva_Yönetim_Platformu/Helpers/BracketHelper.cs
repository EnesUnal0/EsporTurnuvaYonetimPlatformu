namespace Espor_Turnuva_Yönetim_Platformu.Helpers
{
    // Tek eleme turnuvasında tur sayısını ve tur adını hesaplar.
    public static class BracketHelper
    {
        // 2 takım -> 1 tur, 4 takım -> 2 tur, 5-8 takım -> 3 tur
        public static int TotalRounds(int teamCount)
        {
            int rounds = 0;

            for (int size = 1; size < teamCount; size *= 2)
            {
                rounds++;
            }

            return rounds;
        }

        public static string RoundName(int round, int teamCount)
        {
            int roundsLeft = TotalRounds(teamCount) - round;

            switch (roundsLeft)
            {
                case 0: return "Final";
                case 1: return "Yarı final";
                case 2: return "Çeyrek final";
                default: return $"{round}. tur";
            }
        }
    }
}
