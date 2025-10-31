using Xunit;
using ArithmeticLib;
using System;

namespace ArithmeticLib.Tests
{
    public class ArithmeticTests
    {
        private readonly Arithmetic _arithmetic;

        public ArithmeticTests()
        {
            _arithmetic = new Arithmetic();
        }

        [Fact]
        public void SumOfTwoNumbers_ShouldReturnCorrectSum()
        {
            int result = _arithmetic.SumOfTwoNumbers(5, 3);
            Assert.Equal(8, result);
        }

        [Fact]
        public void DifferenceOfTwoNumbers_ShouldReturnCorrectDifference()
        {
            int result = _arithmetic.DifferenceOfTwoNumbers(10, 4);
            Assert.Equal(6, result);
        }

        [Fact]
        public void ProductOfTwoNumbers_ShouldReturnCorrectProduct()
        {
            int result = _arithmetic.ProductOfTwoNumbers(7, 6);
            Assert.Equal(42, result);
        }

        [Fact]
        public void DivisionOfTwoNumbers_ShouldReturnCorrectQuotient()
        {
            int result = _arithmetic.DivisionOfTwoNumbers(20, 5);
            Assert.Equal(4, result);
        }

        [Fact]
        public void DivisionOfTwoNumbers_DivideByZero_ShouldThrowException()
        {
            Assert.Throws<DivideByZeroException>(() => _arithmetic.DivisionOfTwoNumbers(10, 0));
        }
    }
}
