using System.Text;
using Translator.Exceptions;
using Translator.Model.Tokens;

namespace Translator.Model.Parsers.Generation
{
    public class ReadStructure(List<string> tokens, Dictionary<string, string> variables) : IGeneratable
    {
        private List<string> _variablesToRead = tokens;
        private Dictionary<string, string> _variables = variables;

        public void GenerateInstructions(StringBuilder instructions)
        {
            foreach (string name in _variablesToRead)
            {
                if (!_variables.ContainsKey(name))
                    throw new GenerationException($"Неизвестая переменная {name}");
                
                instructions.AppendLine("Invoke StdIn, ADDR Buffer, LengthOf Buffer");
                instructions.AppendLine("Invoke atol, ADDR Buffer");
                instructions.AppendLine($"mov {_variables[name]}, eax");
            }
        }
    }
}
