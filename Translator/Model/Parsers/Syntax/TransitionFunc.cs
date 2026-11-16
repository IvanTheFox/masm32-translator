using Translator.Model.Tokens;

namespace Translator.Model.Parsers.Syntax
{
    public class TransitionFunc(List<Token> newStackHead, bool readInputString, Func<Token, bool> checkStackHead, Func<Token, bool> checkInputHead, string[] expectedInput)
    {
        public readonly List<Token> NewStackHead = newStackHead;
        public readonly bool ReadInputString = readInputString;
        public Func<Token, bool> CheckStackHead { get; protected set; } = checkStackHead;
        public Func<Token, bool> CheckInputHead { get; protected set; } = checkInputHead;
        public readonly string[] ExpectedInput = expectedInput;

        public TransitionFunc(List<Token> newStackHead, bool readInputString, Func<Token, bool> checkStackHead, Func<Token, bool> checkInputHead, string expectedInput)
            : this(newStackHead, readInputString, checkStackHead, checkInputHead, [expectedInput]) { }
    }
}
