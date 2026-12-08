namespace Intrinio.Realtime;

public static class ConditionMapper
{
    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ConditionFlags MapTradeFlagsIex(Intrinio.Realtime.Equities.Trade trade)
    {
        ConditionFlags flags = ConditionFlags.UpdateHighLowConsolidated
                              | ConditionFlags.UpdateLastConsolidated
                              | ConditionFlags.UpdateHighLowMarketCenter
                              | ConditionFlags.UpdateLastMarketCenter
                              | ConditionFlags.UpdateVolumeConsolidated
                              | ConditionFlags.UpdateVolumeMarketCenter;

        // ACTIV sends the IEX sale flags as condition characters.
        foreach (char c in trade.Condition ?? System.String.Empty)
        {
            switch (c)
            {
                case 'I':
                case 'i':
                case 'T':
                case 't':
                    flags = flags & ~ConditionFlags.UpdateHighLowConsolidated
                                  & ~ConditionFlags.UpdateLastConsolidated
                                  & ~ConditionFlags.UpdateHighLowMarketCenter
                                  & ~ConditionFlags.UpdateLastMarketCenter;
                    break;
            }
        }

        return flags;
    }
    
    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ConditionFlags MapQuoteFlagsIex(Intrinio.Realtime.Equities.Quote quote)
    {
        ConditionFlags flags = ~ConditionFlags.None; //Allow all through for now
        return flags;
    }
    
    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ConditionFlags MapTradeFlagsSipCtaA(Intrinio.Realtime.Equities.Trade trade)
    {
        string conditions = trade.Condition;
        if (System.String.IsNullOrWhiteSpace(conditions))
            conditions = "@"; //CTA uses a blank for a regular sale.

        ConditionFlags flags = ConditionFlags.None;
        // An ineligible condition takes precedence over any other condition on the trade.
        ConditionFlags excludedFlags = ConditionFlags.None;

        foreach (char c in conditions)
        {
            switch (c)
            {
                case '@':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'B': //Average Price Trade
                case 'b':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'C':
                case 'c':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'E':
                case 'e':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'F':
                case 'f':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'H':
                case 'h':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'I':
                case 'i':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'K':
                case 'k':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'L':
                case 'l':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'M':
                case 'm':
                    flags = flags | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.CloseMarketCenter;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateVolumeConsolidated
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'N':
                case 'n':
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'O':
                case 'o':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated
                                  | ConditionFlags.OpenConsolidated
                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'P':
                case 'p':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'Q':
                case 'q':
                    flags = flags | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.OpenMarketCenter;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'R':
                case 'r':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'T':
                case 't':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'U':
                case 'u':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'V':
                case 'v':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'X':
                case 'x':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'Z':
                case 'z':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case '4':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case '5':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated
                                  | ConditionFlags.OpenConsolidated;
                    break;
                case '6':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated
                                  | ConditionFlags.CloseConsolidated;
                    break;
                case '7':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case '8': //Reserved
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case '9':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.CloseConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.UpdateVolumeConsolidated
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                default:
                    break;
            }
        }

        return flags & ~excludedFlags;
    }

    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ConditionFlags MapTradeFlagsSipCtaB(Intrinio.Realtime.Equities.Trade trade)
    {
        string conditions = trade.Condition;
        if (System.String.IsNullOrWhiteSpace(conditions))
            conditions = "@"; //CTA uses a blank for a regular sale.

        ConditionFlags flags = ConditionFlags.None;
        // An ineligible condition takes precedence over any other condition on the trade.
        ConditionFlags excludedFlags = ConditionFlags.None;

        foreach (char c in conditions)
        {
            switch (c)
            {
                case '@':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'B': //Average Price Trade
                case 'b':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'C':
                case 'c':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'E':
                case 'e':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'F':
                case 'f':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'H':
                case 'h':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'I':
                case 'i':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'K':
                case 'k':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'L':
                case 'l':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'M':
                case 'm':
                    flags = flags | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.CloseMarketCenter;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateVolumeConsolidated
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'N':
                case 'n':
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'O':
                case 'o':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated
                                  | ConditionFlags.OpenConsolidated
                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'P':
                case 'p':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'Q':
                case 'q':
                    flags = flags | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.OpenMarketCenter;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'R':
                case 'r':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'T':
                case 't':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'U':
                case 'u':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'V':
                case 'v':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case 'X':
                case 'x':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'Z':
                case 'z':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case '4':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case '5':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated
                                  | ConditionFlags.OpenConsolidated;
                    break;
                case '6':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated
                                  | ConditionFlags.CloseConsolidated;
                    break;
                case '7':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case '8': //Reserved
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                case '9':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.CloseConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.UpdateVolumeConsolidated
                                                  | ConditionFlags.OpenMarketCenter;
                    break;
                default:
                    break;
            }
        }

        return flags & ~excludedFlags;
    }

    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ConditionFlags MapTradeFlagsSipUtp(Intrinio.Realtime.Equities.Trade trade)
    {
        if (System.String.IsNullOrWhiteSpace(trade.Condition))
            return ConditionFlags.None;

        ConditionFlags flags = ConditionFlags.None;
        // An ineligible condition takes precedence over any other condition on the trade.
        ConditionFlags excludedFlags = ConditionFlags.None;

        // UTP reserves E as a placeholder with no defined updates.
        foreach (char c in trade.Condition)
        {
            switch (c)
            {
                case '@':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'A':
                case 'a':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'B':
                case 'b':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'C':
                case 'c':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'D':
                case 'd':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'F':
                case 'f':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'G':
                case 'g':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'H':
                case 'h':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'I':
                case 'i':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'K':
                case 'k':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'L':
                case 'l':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'M':
                case 'm':
                    flags = flags | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.CloseMarketCenter;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'N':
                case 'n':
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'O':
                case 'o':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated
                                  | ConditionFlags.OpenConsolidated;
                    break;
                case 'P':
                case 'p':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'Q':
                case 'q':
                    flags = flags | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.OpenMarketCenter;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'R':
                case 'r':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'S':
                case 's':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'T':
                case 't':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'U':
                case 'u':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'V':
                case 'v':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'W':
                case 'w':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'X':
                case 'x':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'Y':
                case 'y':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'Z':
                case 'z':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case '1':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case '4':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case '5':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated
                                  | ConditionFlags.OpenConsolidated;
                    break;
                case '6':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated
                                  | ConditionFlags.CloseConsolidated;
                    break;
                case '7':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                // case '8':
                //     break;
                case '9':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.CloseConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter
                                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                default:
                    break;
            }
        }

        return flags & ~excludedFlags;
    }

    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ConditionFlags MapTradeFlagsSipOtc(Intrinio.Realtime.Equities.Trade trade)
    {
        if (System.String.IsNullOrWhiteSpace(trade.Condition))
            return ConditionFlags.None;

        ConditionFlags flags = ConditionFlags.None;
        // An ineligible condition takes precedence over any other condition on the trade.
        ConditionFlags excludedFlags = ConditionFlags.None;

        // FINRA removed Next Day (N) from TDDS with the move to T+1.
        foreach (char c in trade.Condition)
        {
            switch (c)
            {
                case '@':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateLastConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateLastMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    break;
                case 'C':
                case 'c':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'I':
                case 'i':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'P':
                case 'p':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'R':
                case 'r':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'T':
                case 't':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'U':
                case 'u':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'W':
                case 'w':
                    flags = flags | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateHighLowConsolidated
                                                  | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateHighLowMarketCenter
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                case 'Z':
                case 'z':
                    flags = flags | ConditionFlags.UpdateHighLowConsolidated
                                  | ConditionFlags.UpdateHighLowMarketCenter
                                  | ConditionFlags.UpdateVolumeConsolidated;
                    excludedFlags = excludedFlags | ConditionFlags.UpdateLastConsolidated
                                                  | ConditionFlags.UpdateLastMarketCenter;
                    break;
                default:
                    break;
            }
        }

        return flags & ~excludedFlags;
    }

    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ConditionFlags MapQuoteFlagsSip(Intrinio.Realtime.Equities.Quote quote)
    {
        ConditionFlags flags = ~ConditionFlags.None; //Allow all through for now
        return flags;
    }

    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ConditionFlags MapTradeFlagsNasdaqBasic(Intrinio.Realtime.Equities.Trade trade)
    {
        string condition = trade.Condition;
        if (System.String.IsNullOrWhiteSpace(condition))
            return ConditionFlags.None;

        const ConditionFlags highLow = ConditionFlags.UpdateHighLowConsolidated | ConditionFlags.UpdateHighLowMarketCenter;
        const ConditionFlags last = ConditionFlags.UpdateLastConsolidated | ConditionFlags.UpdateLastMarketCenter;
        const ConditionFlags volume = ConditionFlags.UpdateVolumeConsolidated | ConditionFlags.UpdateVolumeMarketCenter;
        const ConditionFlags open = ConditionFlags.OpenConsolidated | ConditionFlags.OpenMarketCenter;
        const ConditionFlags close = ConditionFlags.CloseConsolidated | ConditionFlags.CloseMarketCenter;

        // Intrinio's zero-size end-of-day summary carries the consolidated close.
        if (condition == "@6 M" && trade.MarketCenter == '!' && trade.Size == 0)
            return highLow | close;

        ConditionFlags flags = highLow | last | volume;

        // Level 1: Settlement type. Next Day (N) is retired.
        switch (condition[0])
        {
            case '@':
                break;
            case 'C':
            case 'c':
            case 'R':
            case 'r':
                flags = flags & ~highLow & ~last;
                break;
            default:
                return ConditionFlags.None;
        }

        // Level 2: Trade-through exemption and auction modifiers.
        char level2 = condition.Length >= 2 ? condition[1] : ' ';
        switch (level2)
        {
            case '5':
            case 'O':
            case 'o':
                flags = flags | open;
                break;
            case '6':
                flags = flags | close;
                break;
            case '4':
                // Last sale is eligible only for the first regular trade of the day.
                flags = flags & ~last;
                break;
            case '7':
                flags = flags & ~highLow & ~last;
                break;
        }

        // Level 3: Extended hours and late reports.
        if (condition.Length >= 3)
        {
            switch (condition[2])
            {
                case 'T':
                case 't':
                case 'U':
                case 'u':
                    flags = flags & ~highLow & ~last;
                    break;
                case 'Z':
                case 'z':
                    flags = flags & ~last;
                    break;
            }
        }

        // Level 4: Case-sensitive special sale conditions.
        if (condition.Length >= 4)
        {
            switch (condition[3])
            {
                case 'H':
                case 'o':
                case 'V':
                case 'W':
                case 'x':
                    flags = flags & ~highLow & ~last;
                    break;
                case 'P':
                    flags = flags & ~last;
                    break;
                case 'M':
                    flags = (flags | close) & ~volume;
                    if (trade.MarketCenter == 'L' || trade.MarketCenter == '2')
                        flags = flags & ~highLow & ~last;
                    break;
                case 'Q':
                    flags = (flags | open) & ~volume & ~last;
                    if (trade.MarketCenter == 'L' || trade.MarketCenter == '2')
                        flags = flags & ~highLow;
                    break;
                case 'X':
                    switch (level2)
                    {
                        case 'F':
                        case 'f':
                        case 'O':
                        case 'o':
                        case '4':
                        case '5':
                        case '6':
                            break;
                        default:
                            flags = flags & ~highLow & ~last;
                            break;
                    }
                    break;
            }
        }

        if ((flags & highLow) == ConditionFlags.None)
            flags = flags & ~open & ~close;

        return flags;
    }
    
    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ConditionFlags MapQuoteFlagsNasdaqBasic(Intrinio.Realtime.Equities.Quote quote)
    {
        ConditionFlags flags = ~ConditionFlags.None; //Allow all through for now
        return flags;
    }
    
    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ConditionFlags MapTradeFlagsCboeOne(Intrinio.Realtime.Equities.Trade trade)
    {
        // The feed adapter has already translated Cboe's wire flags into this decimal mask.
        const ConditionFlags supportedFlags = ConditionFlags.UpdateHighLowConsolidated
                                            | ConditionFlags.UpdateLastConsolidated
                                            | ConditionFlags.UpdateHighLowMarketCenter
                                            | ConditionFlags.UpdateLastMarketCenter
                                            | ConditionFlags.UpdateVolumeConsolidated
                                            | ConditionFlags.UpdateVolumeMarketCenter
                                            | ConditionFlags.OpenConsolidated
                                            | ConditionFlags.OpenMarketCenter
                                            | ConditionFlags.CloseConsolidated
                                            | ConditionFlags.CloseMarketCenter;

        if (System.Int32.TryParse(trade.Condition, System.Globalization.NumberStyles.Integer,
                           System.Globalization.CultureInfo.InvariantCulture, out int flagsInt) &&
            flagsInt >= 0)
            return (ConditionFlags)flagsInt & supportedFlags;

        return ConditionFlags.None;
    }
    
    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ConditionFlags MapTradeFlagsEquitiesEdge(Intrinio.Realtime.Equities.Trade trade)
    {
        ConditionFlags flags = ~ConditionFlags.None; //Allow all through for now
        flags = flags & ~ConditionFlags.OpenConsolidated
                      & ~ConditionFlags.OpenMarketCenter
                      & ~ConditionFlags.CloseConsolidated
                      & ~ConditionFlags.CloseMarketCenter;
        return flags;
    }
    
    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ConditionFlags MapQuoteFlagsCboeOne(Intrinio.Realtime.Equities.Quote quote)
    {
        ConditionFlags flags = ~ConditionFlags.None; //Allow all through for now
        return flags;
    }
    
    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ConditionFlags MapQuoteFlagsEquitiesEdge(Intrinio.Realtime.Equities.Quote quote)
    {
        ConditionFlags flags = ~ConditionFlags.None; //Allow all through for now
        return flags;
    }
    
    private static ConditionFlags MapTradeFlagsOpra(Intrinio.Realtime.Options.Trade trade)
    {
        const ConditionFlags highLow = ConditionFlags.UpdateHighLowConsolidated | ConditionFlags.UpdateHighLowMarketCenter;
        const ConditionFlags last = ConditionFlags.UpdateLastConsolidated | ConditionFlags.UpdateLastMarketCenter;
        const ConditionFlags volume = ConditionFlags.UpdateVolumeConsolidated | ConditionFlags.UpdateVolumeMarketCenter;
        var qualifiers = trade.Qualifiers;

        // Intrinio carries the numeric sale qualifier in the first byte. The session ID is not carried here.
        switch (qualifiers[0])
        {
            case 1: // Cancel
            case 3: // Cancel last
            case 5: // Cancel open
            case 7: // Cancel only trade
            case 15: // Legacy cancel stopped trade
                return ConditionFlags.None;
            case 2: // Late, out of sequence
            case 20: // Legacy benchmark. Last sale requires first-trade state.
                return highLow | volume;
            case 6: // Late opening trade, out of sequence
                return highLow | volume | ConditionFlags.OpenMarketCenter;
            case 8: // Late opening trade, in sequence
                return highLow | last | volume | ConditionFlags.OpenMarketCenter;
            case 47: // Multilateral compression
            case 48: // Extended hours
                return volume;
            case 0: // Regular
            case 4: // Late, in sequence
            case 9: // Electronic execution
            case 10: // Reopening
            case 19: // Intermarket sweep
            case >= 27 and <= 46: // Auction, cross, floor and complex execution qualifiers
            case 11: // Legacy replay qualifiers
            case 12:
            case 13:
            case 14:
            case 16:
            case 17:
            case 18:
            case 24:
                return highLow | last | volume;
            default:
                return ConditionFlags.None;
        }
    }
    
    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ConditionFlags MapQuoteFlagsOpra(Intrinio.Realtime.Options.Quote quote)
    {
        ConditionFlags flags = ~ConditionFlags.None; //Allow all through for now
        flags = flags & ~ConditionFlags.OpenConsolidated
                      & ~ConditionFlags.OpenMarketCenter
                      & ~ConditionFlags.CloseConsolidated
                      & ~ConditionFlags.CloseMarketCenter;
        return flags;
    }
    
    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static ConditionFlags Map(Intrinio.Realtime.Equities.Trade trade)
    {
        switch (trade.SubProvider)
        {
            case Intrinio.Realtime.Equities.SubProvider.IEX:
                return MapTradeFlagsIex(trade);
                break;
            case Intrinio.Realtime.Equities.SubProvider.CTA_A:
                return MapTradeFlagsSipCtaA(trade);
            case Intrinio.Realtime.Equities.SubProvider.CTA_B:
                return MapTradeFlagsSipCtaB(trade);
            case Intrinio.Realtime.Equities.SubProvider.UTP:
                return MapTradeFlagsSipUtp(trade);
            case Intrinio.Realtime.Equities.SubProvider.OTC:
                return MapTradeFlagsSipOtc(trade);
            case Intrinio.Realtime.Equities.SubProvider.NASDAQ_BASIC:
                return MapTradeFlagsNasdaqBasic(trade);
                break;
            case Intrinio.Realtime.Equities.SubProvider.CBOE_ONE:
                return MapTradeFlagsCboeOne(trade);
                break;
            case Intrinio.Realtime.Equities.SubProvider.EQUITIES_EDGE:
                return MapTradeFlagsEquitiesEdge(trade);
                break;
            default:
                return ConditionFlags.None;
        }
    }
    
    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static ConditionFlags Map(Intrinio.Realtime.Equities.Quote quote)
    {
        switch (quote.SubProvider)
        {
            case Intrinio.Realtime.Equities.SubProvider.IEX:
                return MapQuoteFlagsIex(quote);
            case Intrinio.Realtime.Equities.SubProvider.UTP:
            case Intrinio.Realtime.Equities.SubProvider.OTC:
            case Intrinio.Realtime.Equities.SubProvider.CTA_A:    
            case Intrinio.Realtime.Equities.SubProvider.CTA_B:
                return MapQuoteFlagsSip(quote);
            case Intrinio.Realtime.Equities.SubProvider.NASDAQ_BASIC:
                return MapQuoteFlagsNasdaqBasic(quote);
            case Intrinio.Realtime.Equities.SubProvider.CBOE_ONE:
                return MapQuoteFlagsCboeOne(quote);
                break;
            case Intrinio.Realtime.Equities.SubProvider.EQUITIES_EDGE:
                return MapQuoteFlagsEquitiesEdge(quote);
                break;
            default:
                return ConditionFlags.None;
        }
    } 
    
    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static ConditionFlags Map(Intrinio.Realtime.Options.Trade trade)
    {
        return MapTradeFlagsOpra(trade);
    } 
    
    [System.Runtime.CompilerServices.MethodImplAttribute(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static ConditionFlags Map(Intrinio.Realtime.Options.Quote quote)
    {
        return MapQuoteFlagsOpra(quote);
    } 
}
