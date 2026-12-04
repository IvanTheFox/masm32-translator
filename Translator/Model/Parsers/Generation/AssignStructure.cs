using System.Text;
using System.Xml.Linq;
using Translator.Exceptions;
using Translator.Model.Tokens;

namespace Translator.Model.Parsers.Generation
{
    public class AssignStructure : IGeneratable
    {
        private VarToken _assignTarget;
        private Dictionary<string, string> _variables;
        private ExpressionStructure _expression;
        
        public AssignStructure(List<Token> tokens, Dictionary<string, string> variables)
        {
            if (tokens.Count < 3 || tokens[0] is not VarToken assignTarget)
                throw new GenerationException("Обнаружено некорректное присвоение");

            _assignTarget = assignTarget;
            _expression = new ExpressionStructure(tokens.GetRange(2, tokens.Count - 2), variables);
            _variables = variables;
        }

        public void GenerateInstructions(StringBuilder instructions)
        {
            if (!_variables.ContainsKey(_assignTarget.Lexeme))
                throw new GenerationException($"Неизвестая переменная {_assignTarget.Lexeme}");

            _expression.GenerateInstructions(instructions);
            instructions.AppendLine($"mov {_variables[_assignTarget.Lexeme]}, eax");
        }
    }
}
