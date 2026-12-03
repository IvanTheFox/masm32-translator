using Translator.Model.Parsers.Syntax;
using Translator.Model.Tokens;

namespace Translator.Exceptions
{
    public class SyntaxException(string message) : Exception(message)
    {
        private const string MSG_PREFIX = "[Синтаксическая ошибка]: ";
        
        public static SyntaxException GenerateSyntaxException(Token? stackHead, Token? inputHead, List<TransitionFunc> transitions)
        {
            string message = MSG_PREFIX;
            if (stackHead == null && inputHead != null)
                message += $"Неожиданный символ {inputHead} после окончания программы.";
            else if (stackHead != null)
            {
                List<string> expectedInputs = [];
                foreach (TransitionFunc t in  transitions)
                    if (t.CheckStackHead(stackHead))
                        foreach (string s in t.ExpectedInput)
                            if (!expectedInputs.Contains(s))
                                expectedInputs.Add(s);

                if (inputHead == null)
                    message += "Неожиданный конец программы. ";
                else
                    message += $"Неожиданный символ {inputHead}. ";

                if (expectedInputs.Count == 0)
                    message += $"Невозможно предсказать следующий символ.";
                else if (expectedInputs.Count == 1)
                    message += $"Ожидалось {expectedInputs[0]}";
                else
                {
                    message += $"Ожидалось одно из: {expectedInputs[0]}";
                    for (int i = 1; i < expectedInputs.Count; i++)
                        message += $", {expectedInputs[i]}";
                }
            }
            else
                message += "Неизвестная ошибка.";

            return new SyntaxException(message);
        }
    }
}
