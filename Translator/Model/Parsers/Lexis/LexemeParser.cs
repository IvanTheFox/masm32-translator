using System.Text.RegularExpressions;
using Translator.Exceptions;
using Translator.Model.Tokens;

namespace Translator.Model.Parsers.Lexis
{
    public partial class LexemeParser
    {
        private const int MAX_VAR_NAME_LENGTH = 9;

        private static string[] FormatCode(string inputString)
        {
            inputString = inputString.Replace("\n", " ");
            inputString = inputString.Replace("\t", " ");
            inputString = inputString.Replace("\r", " ");
            inputString = inputString.Replace("(", " ( ");
            inputString = inputString.Replace(")", " ) ");
            inputString = inputString.Replace(":", " : ");
            inputString = inputString.Replace(";", " ; ");
            inputString = inputString.Replace(",", " , ");
            inputString = inputString.Replace("+", " + ");
            inputString = inputString.Replace("=", " = ");
            inputString = inputString.Replace("-", " - ");
            inputString = inputString.Replace("/", " / ");

            while (inputString.Contains("  "))
                inputString = inputString.Replace("  ", " ");

            inputString = inputString.Trim();

            if (inputString == "")
                throw new LexicalException("Программа не может быть пустой");

            return inputString.Split(" ");
        }

        public static List<Token> Parse(string inputString)
        {
            string[] tokenList = FormatCode(inputString);

            List<Token> resultList = [];
            foreach (string token in tokenList) 
            {
                if (KeywordToken.StringToKeywordType(token) is KeywordType keywordType)
                    resultList.Add(new KeywordToken(token, keywordType));

                else if (OperatorToken.StringToOperatorType(token) is OperatorType operatorType)
                    resultList.Add(new OperatorToken(token, operatorType));

                else if (DelimiterToken.StringToDelimiterType(token) is DelimiterType delimiterType)
                    resultList.Add(new DelimiterToken(token, delimiterType));

                else if (int.TryParse(token, out int value))
                    resultList.Add(new IntegerToken(token));
                
                else if (Regex.IsMatch(token, @"^[a-zA-Z]+$"))
                    if (token.Length <= MAX_VAR_NAME_LENGTH)
                        resultList.Add(new VarToken(token));
                    else
                        throw new LexicalException($"Название переменной {token} первышает допустимую длину ({MAX_VAR_NAME_LENGTH})");

                else
                    throw new LexicalException($"Некорректное имя переменной {token}. Имя должно состоять только из букв a-z или A-Z");
            }
            return resultList;
        }
    }
}