using System.Text;
using Translator.Exceptions;
using Translator.Model.Tokens;

namespace Translator.Model.Parsers.Generation
{
    public class ExpressionStructure : IGeneratable
    {
        private readonly List<EquationToken> _equation;
        private readonly Dictionary<string, string> _variables;
        private readonly List<EquationToken> _sortedOperators;
        public ExpressionStructure(List<Token> tokens, Dictionary<string, string> variables)
        {
            _equation = TokensToEquation(tokens);
            _variables = variables;
            _sortedOperators = SortOperators();
        }

        private static List<EquationToken> TokensToEquation(List<Token> tokens)
        {
            List<EquationToken> eq = [];
            for (int i = 0; i < tokens.Count; i++)
            {
                switch (tokens[i])
                {
                    // If token is an operator
                    case Token t when t is OperatorToken ot:
                        // If token is a minus (unary/binary)
                        if (ot.Operator == OperatorType.Minus)
                            // If token is a unary minus
                            if (i == 0 ||
                                (tokens[i - 1] is not VarToken &&
                                tokens[i - 1] is not IntegerToken &&
                                !(tokens[i - 1] is DelimiterToken d && d.Delimiter == DelimiterType.RightBracket)))
                                eq.Add(new EquationToken(EquationTokenType.Negate));
                            // If token is a binary minus
                            else
                                eq.Add(new EquationToken(EquationTokenType.Subtract));
                        // If token is not a minus
                        else
                            eq.Add(new EquationToken(ot.Operator switch
                            {
                                OperatorType.Divide => EquationTokenType.Divide,
                                _ => EquationTokenType.Add
                            }));
                        break;

                    // If token is a bracket (open/close)
                    case Token t when t is DelimiterToken dt:
                        eq.Add(new EquationToken(dt.Delimiter switch
                        {
                            DelimiterType.LeftBracket => EquationTokenType.OpeningBracket,
                            _ => EquationTokenType.ClosingBracket
                        }));
                        break;

                    // If token is a variable
                    case Token t when t is VarToken vt:
                        eq.Add(new(EquationTokenType.Variable)
                        {
                            VariableName = vt.Lexeme
                        });
                        break;

                    // If token is a number
                    case Token t when t is IntegerToken it:
                        eq.Add(new(EquationTokenType.Number)
                        {
                            IntValue = it.Value
                        });
                        break;

                    default: break;
                }
            }
            return eq;
        }
        private List<EquationToken> SortOperators()
        {
            // Getting operators levels
            List<EquationToken> operators = [];
            Dictionary<EquationToken, int> operatorLevels = [];
            int level = 0;
            int maxLevel = level;
            foreach (EquationToken token in _equation)
            {
                switch (token.Type)
                {
                    case EquationTokenType.OpeningBracket:
                        level++;
                        break;
                    case EquationTokenType.ClosingBracket:
                        level--;
                        break;
                    default:
                        if (token.IsOperator)
                        {
                            operators.Add(token);
                            operatorLevels.Add(token, level);
                        }
                        break;

                }
                if (level > maxLevel)
                    maxLevel = level;
            }

            // Sorting in following order: unary minus, divide, rest
            List<EquationToken> sortedOperators = [];
            for (level = maxLevel; level >= 0; level--)
            {
                foreach (EquationToken op in operators)
                    if (operatorLevels[op] == level)
                        if (op.Type == EquationTokenType.Negate)
                            sortedOperators.Add(op);
                foreach (EquationToken op in operators)
                    if (operatorLevels[op] == level)
                        if (op.Type == EquationTokenType.Divide)
                            sortedOperators.Add(op);
                foreach (EquationToken op in operators)
                    if (operatorLevels[op] == level)
                        if (!sortedOperators.Contains(op))
                            sortedOperators.Add(op);
            }

            return sortedOperators;
        }
        private Operand ParseEquation(List<EquationToken> _eq)
        {
            // Filtering out the brackets since operator order is already set
            List<EquationToken> eq = [];
            foreach (EquationToken eqToken in _eq)
                if (eqToken.Type != EquationTokenType.OpeningBracket && eqToken.Type != EquationTokenType.ClosingBracket)
                    eq.Add(eqToken);

            // If the equation consists of a single variable/number
            if (eq.Count == 1)
            {
                if (eq[0].Type == EquationTokenType.Variable)
                {
                    string varName = eq[0].GetVariableName(_variables);
                    
                    eq.Add(new EquationToken(EquationTokenType.Operand) { Operand = new VariableOperand(varName) });
                    eq.RemoveAt(0);
                }
                else if (eq[0].Type == EquationTokenType.Number)
                {
                    int intValue = eq[0].GetNumberValue();

                    eq.Add(new EquationToken(EquationTokenType.Operand) { Operand = new NumberOperand(intValue) });
                    eq.RemoveAt(0);
                }
                else
                    throw new GenerationException("Не удалось обработать единственный операнд.");
            }

            // If the equation consists of one or more operations
            foreach (EquationToken token in _sortedOperators)
            {
                // If operator is a unary minus
                int i = eq.IndexOf(token);
                if (token.Type == EquationTokenType.Negate)
                {
                    // Figuring out the operand (the x for -x)
                    Operand operand;
                    if (eq[i + 1].Type == EquationTokenType.Variable)
                        operand = new VariableOperand(eq[i + 1].GetVariableName(_variables));
                    else if (eq[i + 1].Type == EquationTokenType.Number)
                        operand = new NumberOperand(eq[i + 1].GetNumberValue());
                    else if (eq[i + 1].Type == EquationTokenType.Operand)
                        operand = eq[i + 1].GetOperandValue();
                    else
                        throw new GenerationException("Не удалось обработать операнд, не являющийся переменной, числом или подвыражением.");

                    // Folding operation into a token
                    eq.RemoveRange(i, 2);
                    eq.Insert(i, new EquationToken(EquationTokenType.Operand) { Operand = new UnaryMinus(operand) });
                }
                // If operator is binary
                else
                {
                    // Figuring out the left operand
                    Operand leftOperand;
                    if (eq[i - 1].Type == EquationTokenType.Variable)
                        leftOperand = new VariableOperand(eq[i - 1].GetVariableName(_variables));
                    else if (eq[i - 1].Type == EquationTokenType.Number)
                        leftOperand = new NumberOperand(eq[i - 1].GetNumberValue());
                    else if (eq[i - 1].Type == EquationTokenType.Operand)
                        leftOperand = eq[i - 1].GetOperandValue();
                    else
                        throw new GenerationException("Не удалось обработать операнд, не являющийся переменной, числом или подвыражением.");

                    // Figuring out the right operand
                    Operand rightOperand;
                    if (eq[i + 1].Type == EquationTokenType.Variable)
                        rightOperand = new VariableOperand(eq[i + 1].GetVariableName(_variables));
                    else if (eq[i + 1].Type == EquationTokenType.Number)
                        rightOperand = new NumberOperand(eq[i + 1].GetNumberValue());
                    else if (eq[i + 1].Type == EquationTokenType.Operand)
                        rightOperand = eq[i + 1].GetOperandValue();
                    else
                        throw new GenerationException("Не удалось обработать операнд, не являющийся переменной, числом или подвыражением.");

                    // Folding operation into a token
                    eq.RemoveRange(i - 1, 3);
                    eq.Insert(i - 1, new EquationToken(EquationTokenType.Operand)
                    {
                        Operand = new BinaryOperation(token.Type switch
                        {
                            EquationTokenType.Subtract => BinaryOperation.OperationType.Subtract,
                            EquationTokenType.Divide => BinaryOperation.OperationType.Divide,
                            _ => BinaryOperation.OperationType.Add,
                        }, leftOperand, rightOperand)
                    });
                }
            }

            if (eq.Count != 1)
                throw new GenerationException("Не удалось обработать выражение.");
            return eq[0].GetOperandValue();
        }

        public void GenerateInstructions(StringBuilder instructions)
        {
            Operand eq = ParseEquation(_equation);
            eq.GetInstructions(instructions);
        }
    }
}
