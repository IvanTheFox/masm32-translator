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
                throw new Exception();

            _assignTarget = assignTarget;
            _expression = new ExpressionStructure(tokens.GetRange(2, tokens.Count - 2), variables);
            _variables = variables;
        }

        public void GenerateInstructions(StringBuilder instructions)
        {
            _expression.GenerateInstructions(instructions);
            instructions.AppendLine($"mov {_variables[_assignTarget.Lexeme]}, eax");
        }
    }
}
