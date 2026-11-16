using System;
using System.Collections.Generic;
using System.Text;
using Translator.Exceptions;

namespace Translator.Model.Parsers.Generation
{
    public class EquationToken(EquationTokenType type)
    {
        public EquationTokenType Type = type;
        public string? VariableName = null;
        public int? IntValue = null;
        public Operand? Operand = null;
        public bool IsOperator =>
            Type == EquationTokenType.Add ||
            Type == EquationTokenType.Subtract ||
            Type == EquationTokenType.Devide ||
            Type == EquationTokenType.Negate;

        public string GetVariableName(Dictionary<string, string> variables)
        {
            if (VariableName is not string varId)
                throw new GenerationException("Не удалось обработать пустое имя переменной.");
            if (!variables.TryGetValue(varId, out string? varName))
                throw new GenerationException($"Не удалось получить имя переменной по идентификатору {varId}.");
            return varName;
        }

        public int GetNumberValue() =>
            IntValue ?? throw new GenerationException("Не удалось обработать пустую числовую константу.");

        public Operand GetOperandValue() =>
            Operand ?? throw new GenerationException("Не удалось обработать пустой операнд.");
    }

    public enum EquationTokenType
    {
        OpeningBracket = 1,
        ClosingBracket = 2,
        Add = 3,
        Subtract = 4,
        Devide = 5,
        Negate = 6,
        Variable = 7,
        Number = 8,
        Operand = 9
    }
}
