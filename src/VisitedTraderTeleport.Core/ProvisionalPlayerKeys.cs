using System;
using System.Collections.Generic;
using System.Linq;

namespace VisitedTraderTeleport;

// Visits are stored per player, under the player's account id. When that id could not be
// resolved, the record used to fall back to the entity id ("belongs:171", "entity:171").
//
// For the player hosting the world that happened throughout the first session of every new
// world: the game hands the player entity its account data before it has created it, and only
// fills the entity's copy in the next time the world is loaded. From then on the player was
// looked up by account id, and everything recorded in that first session was never found.
internal static class ProvisionalPlayerKeys
{
    public const string BelongsPrefix = "belongs:";
    public const string EntityPrefix = "entity:";

    public static bool IsProvisional(string playerKey)
    {
        return playerKey != null &&
               (playerKey.StartsWith(BelongsPrefix, StringComparison.Ordinal) ||
                playerKey.StartsWith(EntityPrefix, StringComparison.Ordinal));
    }

    // Moves every visit stored under a provisional key to the given player. Returns how many
    // provisional entries were taken over; zero means the database was left alone.
    public static int Adopt(VisitedTraderDatabase database, string playerKey)
    {
        if (database?.VisitsByPlayer == null ||
            string.IsNullOrEmpty(playerKey) ||
            IsProvisional(playerKey))
        {
            return 0;
        }

        List<string> provisionalKeys = database.VisitsByPlayer.Keys.Where(IsProvisional).ToList();
        if (provisionalKeys.Count == 0)
        {
            return 0;
        }

        if (!database.VisitsByPlayer.TryGetValue(playerKey, out HashSet<string> visits) || visits == null)
        {
            visits = new HashSet<string>(StringComparer.Ordinal);
            database.VisitsByPlayer[playerKey] = visits;
        }

        foreach (string provisionalKey in provisionalKeys)
        {
            visits.UnionWith(database.VisitsByPlayer[provisionalKey] ?? new HashSet<string>());
            database.VisitsByPlayer.Remove(provisionalKey);
        }

        return provisionalKeys.Count;
    }
}
