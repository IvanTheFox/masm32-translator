namespace Translator.Model.Tokens
{
    public abstract class Token(string lexeme)
    {
        protected readonly string _lexeme = lexeme;
        public string Lexeme => _lexeme;

        public override string ToString() => _lexeme;
    }
}
