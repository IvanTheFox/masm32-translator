using System.Text;
using Translator.Exceptions;
using Translator.Model.Tokens;

namespace Translator.Model.Parsers.Generation
{
    public class CaseStructure : IGeneratable
    {
        private readonly int _id;
        private readonly ExpressionStructure _caseTarget;
        private readonly List<(int, AssignStructure)> _cases;

        public CaseStructure(int id, List<Token> tokens, Dictionary<string, string> variables)
        {
            _id = id;

            List<Token> targetTokens = [];
            for (int i = 1; !(tokens[i] is KeywordToken kt && kt.Keyword == KeywordType.Of); i++)
                targetTokens.Add(tokens[i]);
            _caseTarget = new ExpressionStructure(targetTokens, variables);

            _cases = [];
            for (int i = 0; i < tokens.Count; i++)
            {
                if (!(tokens[i] is DelimiterToken dt && dt.Delimiter == DelimiterType.Colon))
                    continue;

                if (tokens[i - 1] is not IntegerToken it)
                    throw new GenerationException("Не удалось обработать ключевое значение в CASE структуре.");

                List<Token> assignTokens = [];
                i++;
                for (; !(tokens[i] is DelimiterToken dt2 && dt2.Delimiter == DelimiterType.Semicolon); i++)
                    assignTokens.Add(tokens[i]);
                _cases.Add((it.Value, new AssignStructure(assignTokens, variables)));
            }
        }

        public void GenerateInstructions(StringBuilder instructions)
        {
            _caseTarget.GenerateInstructions(instructions);
            instructions.AppendLine("mov ecx, eax");

            int i = 0;
            foreach ((int n, AssignStructure assignment) in _cases)
            {
                instructions.AppendLine($"cmp ecx, {n}");
                instructions.AppendLine($"je case_{_id}_{i}");
                i++;
            }
            instructions.AppendLine($"jmp end_case_{_id}");

            i = 0;
            foreach ((int n, AssignStructure assignment) in _cases)
            {
                instructions.AppendLine($"case_{_id}_{i}:");
                assignment.GenerateInstructions(instructions);
                instructions.AppendLine($"jmp end_case_{_id}");
                i++;
            }
            instructions.AppendLine($"end_case_{_id}:");
        }
    }
}
