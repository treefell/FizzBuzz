using NUnit.Framework;


namespace Prime.UnitTests.Services
{
    [TestFixture]
    public class FizzBuzzTests
    {
        [TestCase(1, "1")]
        [TestCase(2, "2")]
        [TestCase(3, "Fizz")]
        [TestCase(6, "Fizz")]
        [TestCase(5, "Buzz")]
        [TestCase(10, "Buzz")]
        [TestCase(15, "FizzBuzz")]
        [TestCase(30, "FizzBuzz")]
        [TestCase(53, "53")]
        public void FizzBuzz_TestMultiplesValeurs(int nombreEnEntree, string resultatAttendu)
        {
            string resultat = FizzBuzzCalculator.fizzBuzz(nombreEnEntree);

            Assert.That(resultat, Is.EqualTo(resultatAttendu));
        }
    }

    [TestFixture]
    public class FizzBuzz2Tests
    {
        [TestCase(1, "1")]
        [TestCase(2, "2")]
        [TestCase(3, "Fizz")]
        [TestCase(6, "Fizz")]
        [TestCase(5, "Buzz")]
        [TestCase(10, "Buzz")]
        [TestCase(15, "FizzBuzz")]
        [TestCase(13, "Fizz")]
        [TestCase(52, "Buzz")]
        [TestCase(53, "FizzBuzz")]
        [TestCase(61, "61")]
        public void FizzBuzz_TestMultiplesValeurs(int nombreEnEntree, string resultatAttendu)
        {
            string resultat = FizzBuzzCalculator.fizzBuzz2(nombreEnEntree);

            Assert.That(resultat, Is.EqualTo(resultatAttendu));
        }
    }

    [TestFixture]
    public class FizzBuzz3Tests
    {     
        [Test]
        public void ContainsFizzBuzz3_regularNumber()
        {
            for(int i = 1; i <101; i++)
            {
                string result = FizzBuzzCalculator.fizzBuzz2(4);
                Assert.That(result, Is.EqualTo("4"), "4 shouldn't fizz or buzz");
            }
        }
    }


}