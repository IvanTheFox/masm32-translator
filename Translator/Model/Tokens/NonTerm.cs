namespace Translator.Model.Tokens
{
    public class NonTerm : Token
    {
        public NonTermType Type { get; }

        public NonTerm(string lexeme, NonTermType type) : base(lexeme)
        {
            Type = type;
        }

        public NonTerm(NonTermType type) : base("")
        {
            Type = type;
        }
    }
    public enum NonTermType
    {
        I,
        V,
        V1,
        C,
        C1,
        C2,
        A,
        E,
        S,
        S1,
        S2,
        B,
        O,
        R,
        D,
        X,
        T,
        T1
    }
}
