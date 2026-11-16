namespace Translator.Exceptions
{
    public class LexicalException(string message) : Exception(MSG_PREFIX + message)
    {
        private const string MSG_PREFIX = "[Лексическая ошибка]: ";
    }
}
