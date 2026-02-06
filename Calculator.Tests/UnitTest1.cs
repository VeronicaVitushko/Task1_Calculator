using Task1_Calculator;

namespace Calculator_Tests
{
    public class CalculatorTests
    {
        [Fact]
        public void Add_CorrectSum()
        {
            var calc = new Calculator();

            var result = calc.Add(5, 3);

            Assert.Equal(8, result);
        }

        [Fact]
        public void Subtract_CorrectSubtr()
        {
            var calc = new Calculator();

            var result = calc.Subtract(12, 5);

            Assert.Equal(7, result);
        }

        [Fact]
        public void Multiply_CorrectMultipl()
        {
            var calc = new Calculator();

            var result = calc.Multiply(7, 5);

            Assert.Equal(35, result);
        }

        [Fact]
        public void Divide_CorrectDiv()
        {

            var calc = new Calculator();

            var result = calc.Divide(16, 8);

            Assert.Equal(2, result);
        }
    }
}
