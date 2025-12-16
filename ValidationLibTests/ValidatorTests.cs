namespace ValidationLibTests {
    using Microsoft.VisualStudio.TestTools.UnitTesting;
 
    using Murach.Validation;
 
    [TestClass]
    public sealed class ValidatorTests
    {
        [TestMethod]
        public void IsWithinRange_IsValidReturnsEmptyString()
        {
           
            string value = "9";
            string name = "Price";
            decimal min = 0.0m;
            decimal max = 100.0m;

            string expected = "";

            var result = Validator.IsWithinRange(value, name, min, max);

            Assert.AreEqual(expected, result);
        }
        [TestMethod]
        public void IsWithinRange_InvalidTooSmallReturnsErrorMessage()
        {
            
            string value = "-9";
            string name = "Price";
            decimal min = 0.0m;
            decimal max = 100.0m;

            string expected = $"{name} must be between {min} and {max}.\n";

            
            var result = Validator.IsWithinRange(value, name, min, max);

            
            Assert.IsTrue(result == expected);
        }

        [TestMethod]
        public void IsWithinRange_InvalidTooLargeReturnsErrorMessage()
        {
            // Arrange
            string value = "101";
            string name = "Price";
            decimal min = 0.0m;
            decimal max = 100.0m;

            string expected = $"{name} must be between {min} and {max}.\n";

            // Act
            var result = Validator.IsWithinRange(value, name, min, max);

            // Assert
            Assert.IsTrue(result == expected);
        }

    }
}

