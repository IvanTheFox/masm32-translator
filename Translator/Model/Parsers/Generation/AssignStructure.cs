using Translator.Exceptions;
using Translator.Model.Tokens;
using System.Text;

namespace Translator.Model.Parsers.Generation
{
    public class AssignStructure : IGeneratable
    {
        private VarToken _assignTarget;
        private Dictionary<string, string> _variables;
        private ExpressionStructure _expression;
        
        public AssignStructure(List<Token> tokens, Dictionary<string, string> variables)
        {
            if (tokens.Count < 4 || tokens[0] is not VarToken assignTarget)
                throw new GenerationException("Не удалось обработать присваивание.");

            _assignTarget = assignTarget;
            _expression = new ExpressionStructure(tokens.GetRange(2, tokens.Count - 2), variables);
            _variables = variables;
        }

        public void GenerateInstructions(StringBuilder instructions)
        {
            if (!_variables.TryGetValue(_assignTarget.Lexeme, out string? targetName))
                throw new GenerationException($"Переменная {_assignTarget.Lexeme} не объявлена.");

            _expression.GenerateInstructions(instructions);
            instructions.AppendLine($"mov {targetName}, eax");
        }
    }
}
