using System;
using System.Collections.Generic;

namespace HunterPie.Integrations.Datasources.MonsterHunterWilds.Entity.Enemy;

/// <summary>
/// Per game build monster name overrides. Builds that are not listed here fall
/// back to the regular localization table, so the official game is never affected.
/// </summary>
internal static class MHWildsMonsterNameOverrides
{
    private static readonly Dictionary<string, Dictionary<int, string>> OverridesByVersion = new(StringComparer.OrdinalIgnoreCase)
    {
        // Build 1.110.2.0 (closed beta): monster id 15 is Teostra, while the
        // localization table maps it to another monster.
        ["1.110.2.0"] = new Dictionary<int, string>
        {
            [15] = "炎王龙",
        },
    };

    internal static string? Resolve(string? gameVersion, int monsterId)
    {
        if (string.IsNullOrEmpty(gameVersion))
            return null;

        foreach ((string version, Dictionary<int, string> names) in OverridesByVersion)
        {
            if (!gameVersion.StartsWith(version, StringComparison.OrdinalIgnoreCase))
                continue;

            if (names.TryGetValue(monsterId, out string? name))
                return name;
        }

        return null;
    }
}
