namespace Translator.Model.Tokens
{
    public class VarToken(string lexeme) : Token(lexeme)
    {
        public int IndexLength { get => _lexeme.Length; }
    }
}
