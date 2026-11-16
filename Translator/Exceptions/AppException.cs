namespace Translator.Exceptions
{
    public class AppException(string message) : Exception(MSG_PREFIX + message)
    {
        private const string MSG_PREFIX = "[Ошибка]: ";
    }
}
