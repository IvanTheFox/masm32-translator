using System;
using System.Collections.Generic;
using System.Text;

namespace Translator.Model.Parsers.Generation
{
    public abstract class Operand
    {
        public abstract void GetInstructions(StringBuilder instructions);
    }

    public class BinaryOperation(BinaryOperation.OperationType type, Operand leftOperand, Operand rightOperand) : Operand
    {
        public enum OperationType
        {
            Add = 0,
            Subtract = 1,
            Divide = 2
        }

        public OperationType Type { get; set; } = type;

        public Operand LeftOperand { get; set; } = leftOperand;
        public Operand RightOperand { get; set; } = rightOperand;

        public override void GetInstructions(StringBuilder instructions)
        {
            RightOperand.GetInstructions(instructions);
            instructions.AppendLine("push eax");
            LeftOperand.GetInstructions(instructions);
            instructions.AppendLine("pop ebx");

            switch (Type)
            {
                case OperationType.Add:
                    instructions.AppendLine("add eax, ebx");
                    break;
                case OperationType.Subtract:
                    instructions.AppendLine("sub eax, ebx");
                    break;
                case OperationType.Divide:
                    instructions.AppendLine("cdq");
                    instructions.AppendLine("idiv ebx");
                    break;
            }
        }

        public override string ToString() => $"({LeftOperand}) {Type switch
        {
            OperationType.Subtract => "-",
            OperationType.Divide => "/",
            _ => "+"
        }} ({RightOperand})";
    }

    public class UnaryMinus(Operand operand) : Operand
    {
        public Operand Operand { get; set; } = operand;

        public override void GetInstructions(StringBuilder instructions)
        {
            Operand.GetInstructions(instructions);
            instructions.AppendLine($"neg eax");
        }

        public override string ToString() => $"-({Operand})";
    }

    public class VariableOperand(string name) : Operand
    {
        public string Name { get; set; } = name;
        public override void GetInstructions(StringBuilder instructions)
        {
            instructions.AppendLine($"mov eax, {Name}");
        }

        public override string ToString() => Name;
    }

    public class NumberOperand(int value) : Operand
    {
        public int Value { get; set; } = value;
        public override void GetInstructions(StringBuilder instructions)
        {
            instructions.AppendLine($"mov eax, {Value}");
        }

        public override string ToString() => Value.ToString();
    }
}
