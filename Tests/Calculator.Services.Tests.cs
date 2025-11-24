using Calculator.Repositories.Enums;
using Calculator.Services.Interfaces;
using Calculator.Services.Services;

namespace Tests
{
    public sealed class CalculatorServiceTests
    {
        private readonly ICalculatorService _sut = new CalculatorService();

        [Theory]
        [InlineData(1, 2, 3)]
        [InlineData(-1, -2, -3)]
        [InlineData(1.5, 2.5, 4.0)]
        public void Calculate_Add_ReturnsExpected(double left, double right, double expected)
        {
            var result = _sut.Calculate(left, right, OperatorButtonType.Add);
            Assert.Equal(expected, result, precision: 10);
        }

        [Theory]
        [InlineData(5, 2, 3)]
        [InlineData(-5, -2, -3)]
        [InlineData(2.5, 1.2, 1.3)]
        public void Calculate_Subtract_ReturnsExpected(double left, double right, double expected)
        {
            var result = _sut.Calculate(left, right, OperatorButtonType.Subtract);
            Assert.Equal(expected, result, precision: 10);
        }

        [Theory]
        [InlineData(3, 4, 12)]
        [InlineData(-3, 4, -12)]
        [InlineData(1.5, 2, 3.0)]
        public void Calculate_Multiply_ReturnsExpected(double left, double right, double expected)
        {
            var result = _sut.Calculate(left, right, OperatorButtonType.Multiply);
            Assert.Equal(expected, result, precision: 10);
        }

        [Theory]
        [InlineData(10, 2, 5)]
        [InlineData(-9, 3, -3)]
        [InlineData(7.5, 2.5, 3.0)]
        public void Calculate_Divide_ReturnsExpected(double left, double right, double expected)
        {
            var result = _sut.Calculate(left, right, OperatorButtonType.Divide);
            Assert.Equal(expected, result, precision: 10);
        }

        [Fact]
        public void Calculate_DivideByZero_Throws()
        {
            Assert.Throws<DivideByZeroException>(() => _sut.Calculate(5, 0, OperatorButtonType.Divide));
        }

        [Fact]
        public void Calculate_InvalidOperator_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => _sut.Calculate(1, 1, OperatorButtonType.Equals));
        }
    }
}
