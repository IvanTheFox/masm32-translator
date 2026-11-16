using System.Text;
using Translator.Model.Tokens;

namespace Translator.Model.Parsers.Generation
{
    public class WriteStructure(List<string> varaiblesToWrite, Dictionary<string, string> variables) : IGeneratable
    {
        private List<string> _variablesToWrite = varaiblesToWrite;
        private Dictionary<string, string> _variables = variables;

        public void GenerateInstructions(StringBuilder instructions)
        {
            foreach (string name in _variablesToWrite)
            {
                instructions.AppendLine($"mov eax, {_variables[name]}");
                instructions.AppendLine("Invoke dwtoa, eax, ADDR OutputStr");
                instructions.AppendLine("Invoke StdOut, ADDR OutputStr");
            }
        }
    }
}
