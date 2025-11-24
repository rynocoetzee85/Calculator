using Calculator.Repositories.Enums;

namespace Calculator.Services.Interfaces
{
    public interface ICalculatorService
    {
        double Calculate(double leftOperand, double rightOperand, OperatorButtonType operatorSymbol);
    }
}
