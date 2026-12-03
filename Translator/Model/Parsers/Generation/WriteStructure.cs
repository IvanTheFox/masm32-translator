using System.Text;
using Translator.Model.Tokens;
using Translator.Exceptions;

namespace Translator.Model.Parsers.Generation
{
    public class WriteStructure(List<string> variablesToWrite, Dictionary<string, string> variables) : IGeneratable
    {
        private List<string> _variablesToWrite = variablesToWrite;
        private Dictionary<string, string> _variables = variables;

        public void GenerateInstructions(StringBuilder instructions)
        {
            foreach (string name in _variablesToWrite)
            {
                if (!_variables.TryGetValue(name, out string? varName))
                    throw new GenerationException($"Переменная {name} не объявлена.");

                instructions.AppendLine($"mov eax, {varName}");
                instructions.AppendLine("Invoke dwtoa, eax, ADDR OutputStr");
                instructions.AppendLine("Invoke StdOut, ADDR OutputStr");
            }
        }
    }
}
