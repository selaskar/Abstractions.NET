using System.Text;
using selaskar.Abstractions.Core.Extensions;

namespace Abstractions.Core.Tests.Extensions.CompositeFormatExtensionsTests;

[TestClass]
public class FormatMessage
{
    [TestMethod]
    public void CorrectlyFormatMessage()
    {
        // Arrange
        CompositeFormat sut = CompositeFormat.Parse("Test {0}:{1}");

        // Act
        string result = sut.FormatMessage("x", "y");

        // Assert
        Assert.AreEqual("Test x:y", result);
    }
}
