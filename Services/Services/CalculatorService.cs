using Calculator.Repositories.Enums;
using Calculator.Services.Interfaces;

namespace Calculator.Services.Services
{
    public sealed class CalculatorService : ICalculatorService
    {
        public double Calculate(double leftOperand, double rightOperand, OperatorButtonType operatorSymbol) =>
            operatorSymbol switch
            {
                OperatorButtonType.Add => leftOperand + rightOperand,
                OperatorButtonType.Subtract => leftOperand - rightOperand,
                OperatorButtonType.Multiply => leftOperand * rightOperand,
                OperatorButtonType.Divide => rightOperand != 0 ? leftOperand / rightOperand : throw new DivideByZeroException("Cannot divide by zero."),
                _ => throw new InvalidOperationException("Invalid operator.")
            };
    }
}
