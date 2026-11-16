namespace Translator.Exceptions
{
    public class GenerationException(string message) : Exception(MSG_PREFIX + message)
    {
        private const string MSG_PREFIX = "[Ошибка генерации]: ";
    }
}
