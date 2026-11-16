namespace Translator.Model.Tokens
{
    public class IntegerToken(string lexeme) : Token(lexeme)
    {
        public int Value { get; } = int.Parse(lexeme);
    }
}
