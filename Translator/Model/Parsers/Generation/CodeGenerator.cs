using System.Text;
using Translator.Exceptions;
using Translator.Model.Tokens;

namespace Translator.Model.Parsers.Generation
{
    public class CodeGenerator
    {
        public static string GenerateCode(List<Token> tokens)
        {
            // Initial instructions
            StringBuilder instructions = new();
            instructions.AppendLine(".586");
            instructions.AppendLine(".MODEL flat, stdcall");
            instructions.AppendLine("OPTION CASEMAP:NONE");
            instructions.AppendLine("Include c:\\masm32\\include\\kernel32.inc");
            instructions.AppendLine("Include c:\\masm32\\include\\masm32.inc");
            instructions.AppendLine("IncludeLib c:\\masm32\\lib\\kernel32.lib");
            instructions.AppendLine("IncludeLib c:\\masm32\\lib\\masm32.lib");
            instructions.AppendLine(".DATA");
            instructions.AppendLine("NewLine DB 13, 10, 0");
            instructions.AppendLine(".DATA?");
            instructions.AppendLine("Buffer DB 32 DUP (?)");
            instructions.AppendLine("OutputStr DB 16 DUP (?)");

            // Variable declaration
            Dictionary<string, string> variables = ExtractVariables(tokens);
            foreach (string name in variables.Values)
                instructions.AppendLine($"{name} DWORD ?");

            // Code block generation
            List<IGeneratable> structures = [];
            int i = tokens.FindIndex(token => token is KeywordToken k && k.Keyword == KeywordType.Begin) + 1;
            int caseCount = 0;

            while (!(tokens[i] is KeywordToken k && k.Keyword == KeywordType.End))
            {
                switch (tokens[i])
                {
                    // If an assign structure is found
                    case Token t when t is VarToken:
                        List<Token> assignStructure = [];
                        while (!(tokens[i] is DelimiterToken d && d.Delimiter == DelimiterType.Semicolon))
                            assignStructure.Add(tokens[i++]);
                        structures.Add(new AssignStructure(assignStructure, variables));
                        break;

                    // If a READ structure is found
                    case Token t when t is KeywordToken kt && kt.Keyword == KeywordType.Read:
                        List<string> variablesToRead = [];
                        while (!(tokens[i] is DelimiterToken d && d.Delimiter == DelimiterType.Semicolon))
                            if (tokens[i++] is VarToken v)
                                variablesToRead.Add(v.Lexeme);
                        structures.Add(new ReadStructure(variablesToRead, variables));
                        break;

                    // If a WRITE structure is found
                    case Token t when t is KeywordToken kt && kt.Keyword == KeywordType.Write:
                        List<string> variablesToWrite = [];
                        while (!(tokens[i] is DelimiterToken d && d.Delimiter == DelimiterType.Semicolon))
                            if (tokens[i++] is VarToken v)
                                variablesToWrite.Add(v.Lexeme);
                        structures.Add(new WriteStructure(variablesToWrite, variables));
                        break;

                    // If a CASE structure is found
                    case Token t when t is KeywordToken kt && kt.Keyword == KeywordType.Case:
                        List<Token> caseTokens = [];
                        while(!(tokens[i] is KeywordToken kt2 && kt2.Keyword == KeywordType.Endcase))
                            caseTokens.Add(tokens[i++]);
                        structures.Add(new CaseStructure(caseCount++, caseTokens, variables));
                        break;

                    default: break;
                }
                i++;
            }

            instructions.AppendLine(".CODE");
            instructions.AppendLine("Start:");
            foreach (IGeneratable structure in structures)
                structure.GenerateInstructions(instructions);
            instructions.AppendLine("Invoke StdIn, ADDR Buffer, LengthOf Buffer");
            instructions.AppendLine("Invoke ExitProcess, 0");
            instructions.AppendLine("End Start");

            return instructions.ToString();
        }

        public static Dictionary<string, string> ExtractVariables(List<Token> tokens)
        {
            int varListStart = tokens.FindIndex(0, token => token is KeywordToken k && k.Keyword == KeywordType.Var) + 1;
            int varListEnd = tokens.FindIndex(0, token => token is DelimiterToken d && d.Delimiter == DelimiterType.Colon);

            Dictionary<string, string> variables = [];
            for (int i = varListStart, j = 0; i < varListEnd; i++, j++)
                if (tokens[i] is VarToken v)
                    if (!variables.ContainsKey(v.Lexeme))
                        variables.Add(v.Lexeme, $"var_{j}");
                    else
                        throw new GenerationException($"Множественное объявление переменной {v.Lexeme}");

            return variables;
        }
    }
}
