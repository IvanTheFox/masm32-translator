using Translator.Exceptions;
using Translator.Model.Tokens;

namespace Translator.Model.Parsers.Syntax
{
    public class SyntaxParser
    {
        private static readonly List<TransitionFunc> _transitions = [
            // Group 1
            new(
                [
                    new KeywordToken(KeywordType.End),
                    new NonTerm(NonTermType.C),
                    new KeywordToken(KeywordType.Begin),
                    new KeywordToken(KeywordType.Integer),
                    new DelimiterToken(DelimiterType.Colon),
                    new NonTerm(NonTermType.V),
                ],
                true,
                top => top is NonTerm n && n.Type == NonTermType.I,
                inp => inp is KeywordToken k && k.Keyword == KeywordType.Var,
                "ключевое слово VAR"
            ),
            new(
                [
                    new NonTerm(NonTermType.V1)
                ],
                true,
                top => top is NonTerm n && n.Type == NonTermType.V,
                inp => inp is VarToken,
                "имя переменной"
            ),
            new(
                [
                    new DelimiterToken(DelimiterType.Semicolon),
                    new NonTerm(NonTermType.E),
                    new OperatorToken(OperatorType.Assign)
                ],
                true,
                top => top is NonTerm n && n.Type == NonTermType.A,
                inp => inp is VarToken,
               "имя переменной"
            ),
            new(
                [
                    new NonTerm(NonTermType.S)
                ],
                true,
                top => top is NonTerm n && n.Type == NonTermType.E,
                inp => inp is OperatorToken o && o.Operator == OperatorType.Minus,
                "-"
            ),
            new(
                [
                    new DelimiterToken(DelimiterType.RightBracket),
                    new NonTerm(NonTermType.E)
                ],
                true,
                top => top is NonTerm n && n.Type == NonTermType.S1,
                inp => inp is DelimiterToken d && d.Delimiter == DelimiterType.LeftBracket,
                "("
            ),
            new(
                [

                ],
                true,
                top => top is NonTerm n && n.Type == NonTermType.B,
                inp => inp is OperatorToken o
                        && (o.Operator == OperatorType.Plus
                            || o.Operator == OperatorType.Minus
                            || o.Operator == OperatorType.Divide),
                ["+", "-", "/"]
            ),
            new(
                [],
                true,
                top => top is NonTerm n && n.Type == NonTermType.O,
                inp => inp is VarToken || inp is IntegerToken,
                ["имя переменной", "число"]
            ),
            new(
                [
                    new DelimiterToken(DelimiterType.Semicolon),
                    new DelimiterToken(DelimiterType.RightBracket),
                    new NonTerm(NonTermType.V),
                    new DelimiterToken(DelimiterType.LeftBracket)
                ],
                true,
                top => top is NonTerm n && n.Type == NonTermType.R,
                inp => inp is KeywordToken k && k.Keyword == KeywordType.Read,
                "ключевое слово READ"
            ),
            new(
                [
                    new NonTerm(NonTermType.T),
                    new KeywordToken(KeywordType.Of),
                    new NonTerm(NonTermType.E)
                ],
                true,
                top => top is NonTerm n && n.Type == NonTermType.D,
                inp => inp is KeywordToken k && k.Keyword == KeywordType.Case,
                "ключевое слово CASE"
            ),
            new(
                [
                    new NonTerm(NonTermType.T1),
                    new NonTerm(NonTermType.A),
                    new DelimiterToken(DelimiterType.Colon)
                ],
                true,
                top => top is NonTerm n && n.Type == NonTermType.T,
                inp => inp is IntegerToken,
                "число"
            ),
            new(
                [

                ],
                true,
                top => top is NonTerm n && n.Type == NonTermType.T1,
                inp => inp is KeywordToken k && k.Keyword == KeywordType.Endcase,
                "ключевое слово END_CASE"
            ),
            new(
                [
                    new DelimiterToken(DelimiterType.Semicolon),
                    new DelimiterToken(DelimiterType.RightBracket),
                    new NonTerm(NonTermType.V),
                    new DelimiterToken(DelimiterType.LeftBracket),
                ],
                true,
                top => top is NonTerm n && n.Type == NonTermType.X,
                inp => inp is KeywordToken k && k.Keyword == KeywordType.Write,
                "ключевое слово WRITE"
            ),
            // Group 2
            new(
                [
                    new NonTerm(NonTermType.V)
                ],
                false,
                top => top is NonTerm n && n.Type == NonTermType.V1,
                inp => inp is VarToken,
                "имя переменной"
            ),
            new(
                [
                    new NonTerm(NonTermType.C2),
                    new NonTerm(NonTermType.C1)
                ],
                false,
                top => top is NonTerm n && n.Type == NonTermType.C,
                inp => (inp is VarToken) ||
                    (inp is KeywordToken k
                        && (k.Keyword == KeywordType.Read
                            || k.Keyword == KeywordType.Case
                            || k.Keyword == KeywordType.Write)),
                ["имя переменной", "ключевое слово READ", "ключевое слово CASE", "ключевое слово WRITE"]
            ),
            new(
                [
                    new NonTerm(NonTermType.C)
                ],
                false,
                top => top is NonTerm n && n.Type == NonTermType.C2,
                inp => inp is VarToken ||
                    (inp is KeywordToken k
                        && (k.Keyword == KeywordType.Read
                            || k.Keyword == KeywordType.Case
                            || k.Keyword == KeywordType.Write)),
                ["имя переменной", "ключевое слово READ", "ключевое слово CASE", "ключевое слово WRITE"]
            ),
            new(
                [
                    new NonTerm(NonTermType.A)
                ],
                false,
                top => top is NonTerm n && n.Type == NonTermType.C1,
                inp => inp is VarToken,
                "имя переменной"
            ),
            new(
                [
                    new NonTerm(NonTermType.R)
                ],
                false,
                top => top is NonTerm n && n.Type == NonTermType.C1,
                inp => inp is KeywordToken k && k.Keyword == KeywordType.Read,
                "ключевое слово READ"
            ),
            new(
                [
                    new NonTerm(NonTermType.D)
                ],
                false,
                top => top is NonTerm n && n.Type == NonTermType.C1,
                inp => inp is KeywordToken k && k.Keyword == KeywordType.Case,
                "ключевое слово CASE"
            ),
            new(
                [
                    new NonTerm(NonTermType.X)
                ],
                false,
                top => top is NonTerm n && n.Type == NonTermType.C1,
                inp => inp is KeywordToken k && k.Keyword == KeywordType.Write,
                "ключевое слово WRITE"
            ),
            new(
                [
                    new NonTerm(NonTermType.S)
                ],
                false,
                top => top is NonTerm n && n.Type == NonTermType.E,
                inp => (inp is DelimiterToken d && d.Delimiter == DelimiterType.LeftBracket)
                    || inp is VarToken
                    || inp is IntegerToken,
                ["(", "имя переменной", "число"]
            ),
            new(
                [
                    new NonTerm(NonTermType.S2),
                    new NonTerm(NonTermType.S1)
                ],
                false,
                top => top is NonTerm n && n.Type == NonTermType.S,
                inp => (inp is DelimiterToken d && d.Delimiter == DelimiterType.LeftBracket)
                    || inp is VarToken
                    || inp is IntegerToken,
                ["(", "имя переменной", "число"]
            ),
            new(
                [
                    new NonTerm(NonTermType.S),
                    new NonTerm(NonTermType.B)
                ],
                false,
                top => top is NonTerm n && n.Type == NonTermType.S2,
                inp => inp is OperatorToken o
                        && (o.Operator == OperatorType.Plus
                            || o.Operator == OperatorType.Minus
                            || o.Operator == OperatorType.Divide),
                ["+", "-", "/"]
            ),
            new(
                [
                    new NonTerm(NonTermType.O)
                ],
                false,
                top => top is NonTerm n && n.Type == NonTermType.S1,
                inp => (inp is DelimiterToken d && d.Delimiter == DelimiterType.LeftBracket)
                    || inp is VarToken
                    || inp is IntegerToken,
                ["(", "имя переменной", "число"]
            ),
            new(
                [
                    new NonTerm(NonTermType.T)
                ],
                false,
                top => top is NonTerm n && n.Type == NonTermType.T1,
                inp => inp is IntegerToken,
                "число"
            ),

            // Group 3
            new(
                [],
                false,
                top => top is NonTerm n && n.Type == NonTermType.V1,
                inp => inp is DelimiterToken d
                        && (d.Delimiter == DelimiterType.Colon
                            || d.Delimiter == DelimiterType.RightBracket),
                [":", ")"]
            ),
            new(
                [],
                false,
                top => top is NonTerm n && n.Type == NonTermType.C2,
                inp => inp is KeywordToken k && k.Keyword == KeywordType.End,
                "ключевое слово END"
            ),
            new(
                [],
                false,
                top => top is NonTerm n && n.Type == NonTermType.S2,
                inp => (inp is DelimiterToken d
                        && (d.Delimiter == DelimiterType.Semicolon
                            || d.Delimiter == DelimiterType.RightBracket))
                    || (inp is KeywordToken k && k.Keyword == KeywordType.Of),
                [";", ")", "ключевое слово OF"]
            ),

            // Group 4
            new(
                [],
                true,
                top => top is KeywordToken k && k.Keyword == KeywordType.Integer,
                inp => inp is KeywordToken k2 && k2.Keyword == KeywordType.Integer,
                "ключевое слово INTEGER"
            ),
            new(
                [],
                true,
                top => top is KeywordToken k && k.Keyword == KeywordType.Begin,
                inp => inp is KeywordToken k2 && k2.Keyword == KeywordType.Begin,
                "ключевое слово BEGIN"
            ),
            new(
                [],
                true,
                top => top is KeywordToken k && k.Keyword == KeywordType.End,
                inp => inp is KeywordToken k2 && k2.Keyword == KeywordType.End,
                "ключевое слово END"
            ),
            new(
                [],
                true,
                top => top is KeywordToken k && k.Keyword == KeywordType.Of,
                inp => inp is KeywordToken k2 && k2.Keyword == KeywordType.Of,
                "ключевое слово OF"
            ),
            new(
                [],
                true,
                top => top is DelimiterToken d && d.Delimiter == DelimiterType.LeftBracket,
                inp => inp is DelimiterToken d2 && d2.Delimiter == DelimiterType.LeftBracket,
                "("
            ),
            new(
                [],
                true,
                top => top is DelimiterToken d && d.Delimiter == DelimiterType.RightBracket,
                inp => inp is DelimiterToken d2 && d2.Delimiter == DelimiterType.RightBracket,
                ")"
            ),
            new(
                [],
                true,
                top => top is OperatorToken o && o.Operator == OperatorType.Assign,
                inp => inp is OperatorToken o2 && o2.Operator == OperatorType.Assign,
                "="
            ),
            new(
                [],
                true,
                top => top is DelimiterToken d && d.Delimiter == DelimiterType.Colon,
                inp => inp is DelimiterToken d2 && d2.Delimiter == DelimiterType.Colon,
                ":"
            ),
            new(
                [],
                true,
                top => top is DelimiterToken d && d.Delimiter == DelimiterType.Semicolon,
                inp => inp is DelimiterToken d2 && d2.Delimiter == DelimiterType.Semicolon,
                ";"
            )
        ];

        public static void Parse(List<Token> tokens)
        { 
            Stack<Token> stack = new();
            stack.Push(new NonTerm(NonTermType.I));

            int pos = 0;

            while (stack.Count > 0)
            {
                var top = stack.Peek();

                if (pos >= tokens.Count)
                    throw SyntaxException.GenerateSyntaxException(top, null, _transitions);

                var cur = tokens[pos];

                var transition = _transitions.FirstOrDefault(t => t.CheckStackHead(top) && t.CheckInputHead(cur)) ??
                    throw SyntaxException.GenerateSyntaxException(top, cur, _transitions);

                if (transition.ReadInputString)
                    pos++;

                stack.Pop();

                foreach (Token token in transition.NewStackHead)
                    stack.Push(token);
            }
            if (pos < tokens.Count)
                throw SyntaxException.GenerateSyntaxException(null, tokens[pos], _transitions);
        }
    }
}
