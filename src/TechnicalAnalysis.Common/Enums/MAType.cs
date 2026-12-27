// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Common;

/// <summary>
/// Moving Average Type
/// </summary>
public enum MAType
{
    /// <summary>
    /// Simple Moving Average
    /// </summary>
    Sma,

    /// <summary>
    /// Exponential Moving Average
    /// </summary>
    Ema,
        
    /// <summary>
    /// Weight Moving Average
    /// </summary>
    Wma,
        
    /// <summary>
    /// Double Exponential Moving Average
    /// </summary>
    Dema,
        
    /// <summary>
    /// Triple Exponential Moving Average
    /// </summary>
    Tema,
        
    /// <summary>
    /// Triangular Moving Average
    /// </summary>
    Trima,
        
    /// <summary>
    /// Kaufman's Adaptive Moving Average
    /// </summary>
    Kama,
        
    /// <summary>
    /// MESA Adaptive Moving Average
    /// </summary>
    Mama,
        
    /// <summary>
    /// Tilson T3 Moving Average
    /// </summary>
    T3,

    /// <summary>
    /// Hull Moving Average
    /// </summary>
    Hma = 9,

    /// <summary>
    /// Zero-Lag Exponential Moving Average
    /// </summary>
    Zlema = 12,

    /// <summary>
    /// Wilder's Smoothed Moving Average
    /// </summary>
    Rma = 13,

    /// <summary>
    /// Variable Index Dynamic Average
    /// </summary>
    Vidya = 14,

    /// <summary>
    /// Arnaud Legoux Moving Average
    /// </summary>
    Alma = 15,

    /// <summary>
    /// Super Smoother Filter
    /// </summary>
    Ssf = 16
}
