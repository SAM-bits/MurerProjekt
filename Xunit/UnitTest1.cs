using MurerProjekt.Model;
using MurerProjekt.Repository;
using MurerProjekt.Service;
using Xunit;

namespace Xunit
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            ProjectHouse test = new();
            MaterialsRepo materialsCreater = new();
            AdditionRepo getPrice = new();

            //Arrange
            AmountService amount = new(materialsCreater, test, getPrice);
            test.HouseOverAllM2 = 150;

            //Act
            double result = amount.AmountOfBrickByM2(test);

            //Assert
            Assert.Equal(9900, result);
        }

        [Theory]
        [InlineData("saif123")]
        [InlineData("saif!")]
        [InlineData("S")]
        [InlineData("    ")]
        [InlineData("Anne Marie")]
        public void PersonCreater(string name)
        {
            //Arrange
            Person person = new();

            //Act
            try
            {
                person.FirstName = name;
            }
            catch (ArgumentException)
            {
                //Assert
                return;
            }

            Assert.Fail("Fejl opstaået");
        }
    }
}