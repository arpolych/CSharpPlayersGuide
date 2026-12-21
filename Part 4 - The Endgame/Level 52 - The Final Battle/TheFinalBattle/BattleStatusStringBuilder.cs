namespace TheFinalBattle
{
    namespace BattleStatus
    {
        /// <summary>
        /// Log that we'll be used in keeping track of items in the battle game.
        /// </summary>
        public sealed class InfoLog
        {
            /// <summary>
            /// list of log info.
            /// </summary>
            private List<Info> Log { get; } = [];

            /// <summary>
            /// Appends new info at the end of the current log object.
            /// </summary>
            /// <param name="newInfo">New log info to add.</param>
            public void Append(Info newInfo)
            {
                Log.Add(newInfo);
            }

            /// <summary>
            /// Appends a new info with whitespace.
            /// </summary>
            /// <param name="newInfo">The new info to add.</param>
            /// <param name="whitespace">Whitespace count.</param>
            public void AppendWithinWhitespace(Info newInfo, int whitespace)
            {
                int textLength = newInfo.Text.Length;

                whitespace -= textLength;
                newInfo.ChangeWhitespace(whitespace);
                Log.Add(newInfo);
            }

            /// <summary>
            /// Prints the log to the console.
            /// </summary>
            public void PrintToConsole()
            {
                foreach (var info in Log)
                {
                    ColoredConsole.Write($"{info}", info.TextColor);
                }
            }
        }

        /// <summary>
        /// Holds the information that will be printed in console once needed.
        /// Includes aid with console text color and whitespace creation.
        /// </summary>
        public class Info
        {
            /// <summary>
            /// Text of the info.
            /// </summary>
            public string Text { get; private set; }
            /// <summary>
            /// Color of the info text.
            /// </summary>
            public ConsoleColor TextColor { get; } = ConsoleColor.White;
            /// <summary>
            /// Whitespace of the info.
            /// </summary>
            public int Whitespace { get; private set; } = 0;
            /// <summary>
            /// String representation of the whitespaces.
            /// </summary>
            private string _whitespaceStr = string.Empty;

            /// <summary>
            /// Creates an Info object based on 3 settings.
            /// </summary>
            /// <param name="text">Text inside the Info.</param>
            /// <param name="textColor">Color of the text.</param>
            /// <param name="whitespace">Whitespace of the Info.</param>
            public Info(string text,
                        ConsoleColor textColor = ConsoleColor.White,
                        int whitespace = 0)
            {
                Text = text;
                TextColor = textColor;
                Whitespace = whitespace;
                ConstructWhitespaceStr();
            }

            /// <summary>
            /// Creates the whitespace string (based on the whitespace number).
            /// </summary>
            private void ConstructWhitespaceStr()
            {
                _whitespaceStr = string.Empty;

                for (int i = 0; i < Whitespace; i++)
                {
                    _whitespaceStr += " ";
                }
            }

            /// <summary>
            /// Changes the whitespace number of the info object and re-constructs its
            /// whitespace string.
            /// </summary>
            /// <param name="newWhitespace">The new whitespace count.</param>
            public void ChangeWhitespace(int newWhitespace)
            {
                Whitespace = newWhitespace;
                ConstructWhitespaceStr();
            }

            /// <summary>
            /// Returns a string object with this format: {whitespaceStr}{Text}.
            /// </summary>
            /// <returns>String representation of the Info object.</returns>
            public override string ToString()
            {
                return $"{_whitespaceStr}{Text}";
            }
        }
    }
}
