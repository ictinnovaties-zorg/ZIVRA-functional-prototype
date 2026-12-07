using QSD_Client_plugin.Enums;
using QSD_Client_plugin.Models.Adapters.Hands;
using QSD_Client_plugin.Models.Factories;

namespace ZIVRA.TESTS
{
    public class HandFactoryTests
    {
        [Fact]
        public void CreateAdapter_WithXrHandsPackage_ReturnsXrBodyHandsAdapter()
        {
            // Arrange
            var supportedHandPackage = SupportedHandPackages.Xrhands;
            var handFactory = new HandFactory(supportedHandPackage);

            // Act
            var adapter = handFactory.CreateAdapter();

            // Assert
            Assert.IsType<XrBodyHandsAdapter>(adapter); // Ensure it returns the correct type
        }

        [Fact]
        public void CreateAdapter_WithUnsupportedPackage_ThrowsArgumentException()
        {
            // Arrange
            var unsupportedPackage = (SupportedHandPackages)999; // Using an invalid enum value
            var handFactory = new HandFactory(unsupportedPackage);

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => handFactory.CreateAdapter());
            Assert.Equal("999 is not a supported package", exception.Message); // Verify the exception message
        }
    }
}