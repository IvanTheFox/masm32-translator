namespace Translator.Model
{
    public class OutputStream
    {
        private readonly List<string> _messages = [];

        public event Action? OutputChanged;

        public string GetMessages() 
        {
            string messages = "";
            foreach (string message in _messages)
                messages += message + "\r\n";
            return messages;
        }

        public void Print(string line)
        {
            _messages.Add(line);
            OutputChanged?.Invoke();
        }

        public void Clear() => _messages.Clear();
    }
}
