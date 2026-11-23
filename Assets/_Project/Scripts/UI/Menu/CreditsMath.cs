using System.Text;

namespace EchoGame.UI.Menu
{
    /// <summary>Pure helpers for the credits screen (task 4.4), kept apart so EditMode tests can check them.</summary>
    public static class CreditsMath
    {
        /// <summary>
        /// The whole credits as one rich text string: each heading in <paramref name="headingHex"/> (RRGGBB),
        /// its lines under it, a blank line between sections. Empty sections and blank lines at the start or end
        /// of a section are skipped.
        /// Built once when the screen is set up, so the allocation does not matter.
        /// </summary>
        public static string BuildText(CreditsSection[] sections, string headingHex)
        {
            var builder = new StringBuilder(512);
            if (sections == null)
            {
                return string.Empty;
            }

            bool isFirst = true;
            foreach (CreditsSection section in sections)
            {
                bool hasHeading = !string.IsNullOrWhiteSpace(section.Heading);
                bool hasLines = !string.IsNullOrWhiteSpace(section.Lines);
                if (!hasHeading && !hasLines)
                {
                    continue;
                }

                if (!isFirst)
                {
                    builder.Append('\n').Append('\n');
                }

                isFirst = false;
                bool isLineStart = true;
                if (hasHeading)
                {
                    builder.Append("<color=#").Append(headingHex).Append('>').Append(section.Heading.Trim()).Append("</color>");
                    isLineStart = false;
                }

                if (!hasLines)
                {
                    continue;
                }

                // Blank lines inside a section are kept (a small gap between two credits); those around it are not.
                foreach (string raw in section.Lines.Trim().Split('\n'))
                {
                    string line = raw.Trim();
                    if (!isLineStart)
                    {
                        builder.Append('\n');
                    }

                    builder.Append(line);
                    isLineStart = false;
                }
            }

            return builder.ToString();
        }

        /// <summary>
        /// Moves the roll up by <paramref name="delta"/> pixels. The offset is how far the top of the text has
        /// moved above the top of the window: 0 shows the start. Once the text has left the top, it starts
        /// again from just under the bottom of the window.
        /// </summary>
        public static float Advance(float offset, float delta, float contentHeight, float windowHeight)
        {
            offset += delta;
            if (offset > contentHeight)
            {
                offset = -windowHeight;
            }

            return offset;
        }
    }
}
