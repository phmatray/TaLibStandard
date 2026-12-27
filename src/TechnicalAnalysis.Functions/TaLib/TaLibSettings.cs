// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions.TaLib;

// What the imported calculations read from this library: the settings of TACore.Globals.
internal static partial class TaLibCore
{
    private const int IndexMax = 100_000_000;

    private static bool SeedsWithFirstBar => TACore.Globals.Compatibility == Compatibility.Metastock;

    // Functions that TACore.Globals does not know have no unstable period to set.
    private static int UnstableCount(FuncUnstId id)
        => id == FuncUnstId.FuncUnstNone ? 0 : (int)TACore.Globals.UnstablePeriod[id];
}
