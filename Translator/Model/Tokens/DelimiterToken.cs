namespace Translator.Model.Tokens
{
    public class DelimiterToken : Token
    {
        public DelimiterType Delimiter;

        public DelimiterToken(string lexeme, DelimiterType delimiter) : base(lexeme)
        {
            Delimiter = delimiter;
        }
        public DelimiterToken(DelimiterType delimiter) : base(DelimiterTypesNames[delimiter])
        {
            Delimiter = delimiter;
        }

        public static readonly Dictionary<DelimiterType, string> DelimiterTypesNames = new()
        {
            { DelimiterType.LeftBracket, "(" },
            { DelimiterType.RightBracket, ")" },
            { DelimiterType.Colon, ":" },
            { DelimiterType.Semicolon, ";" }

        };

        public static string DelimiterTypeToString(DelimiterType type) => DelimiterTypesNames[type];
        public static DelimiterType? StringToDelimiterType(string str)
        {
            foreach (var type in DelimiterTypesNames)
                if (type.Value == str)
                    return type.Key;
            return null;
        }

    }
    public enum DelimiterType
    {
        LeftBracket,
        RightBracket,
        Colon,
        Semicolon
    }

}
