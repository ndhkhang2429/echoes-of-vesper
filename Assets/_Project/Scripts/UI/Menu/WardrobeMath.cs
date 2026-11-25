namespace EchoGame.UI.Menu
{
    /// <summary>What a wardrobe item can do right now, from the player's point of view (tasks 4.4c, 4.4d).</summary>
    public enum WardrobeItemState
    {
        Worn,
        Owned,
        Affordable,
        TooExpensive,
    }

    /// <summary>
    /// The texts and rules of the WARDROBE screen (task 4.4c), kept apart from the MonoBehaviour so they can be tested.
    /// Strings are built only when the selection changes or after a purchase, never per frame.
    /// </summary>
    public static class WardrobeMath
    {
        public static WardrobeItemState StateOf(bool isWorn, bool isOwned, int price, int tokens)
        {
            if (isWorn)
            {
                return WardrobeItemState.Worn;
            }

            if (isOwned)
            {
                return WardrobeItemState.Owned;
            }

            return price <= tokens ? WardrobeItemState.Affordable : WardrobeItemState.TooExpensive;
        }

        /// <summary>"1 TOKEN", "3 TOKENS", "FREE".</summary>
        public static string FormatPrice(int price)
        {
            if (price <= 0)
            {
                return "FREE";
            }

            return price == 1 ? "1 TOKEN" : price + " TOKENS";
        }

        /// <summary>Short text at the right end of a row.</summary>
        public static string RowStatus(WardrobeItemState state, int price)
        {
            switch (state)
            {
                case WardrobeItemState.Worn:
                    return "WORN";
                case WardrobeItemState.Owned:
                    return "OWNED";
                default:
                    return FormatPrice(price);
            }
        }

        /// <summary>The line under the preview that says what Enter does.</summary>
        public static string Hint(WardrobeItemState state, int price, int tokens)
        {
            return Hint(state, price, tokens, false);
        }

        /// <summary>
        /// The line under the preview. <paramref name="canTakeOff"/>: an accessory (task 4.4d) can be taken off with
        /// Enter; a colour set cannot (some colours are always worn).
        /// </summary>
        public static string Hint(WardrobeItemState state, int price, int tokens, bool canTakeOff)
        {
            switch (state)
            {
                case WardrobeItemState.Worn:
                    return canTakeOff ? "ENTER  TAKE OFF" : "WEARING NOW";
                case WardrobeItemState.Owned:
                    return "ENTER  WEAR";
                case WardrobeItemState.Affordable:
                    return "ENTER  BUY";
                default:
                    int missing = price - tokens;
                    return "NEED " + missing + (missing == 1 ? " MORE TOKEN" : " MORE TOKENS");
            }
        }

        /// <summary>"TOKENS 12".</summary>
        public static string FormatTokens(int tokens)
        {
            return "TOKENS " + tokens;
        }

        /// <summary>Which preview frame to show after <paramref name="seconds"/>, looping.</summary>
        public static int PreviewFrame(float seconds, float framesPerSecond, int frameCount)
        {
            if (frameCount <= 0 || framesPerSecond <= 0f || seconds <= 0f)
            {
                return 0;
            }

            return (int)(seconds * framesPerSecond) % frameCount;
        }
    }
}
