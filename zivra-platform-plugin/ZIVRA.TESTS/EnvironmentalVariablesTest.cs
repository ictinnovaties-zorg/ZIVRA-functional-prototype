using System.Reflection;
using QSD_Client_plugin.Utils;

namespace ZIVRA.TESTS
{
    public class EnvironmentalVariablesUtilsTests
    {
        private void SetupMockConfiguration(Dictionary<string, string> inMemorySettings)
        {
            // Use reflection to set the private field _configuration
            var field = typeof(EnvironmentalVariablesUtils).GetField("_configuration", BindingFlags.Static | BindingFlags.NonPublic);
            field?.SetValue(null, inMemorySettings);
        }

        [Fact]
        public void GetZivraApiUrl_ShouldReturnCorrectValue()
        {
            // Arrange: Mock configuration
            var inMemorySettings = new Dictionary<string, string>
            {
                { "ZIVRA_BACKEND_URL", "https://api.zivra.com" }
            };
            SetupMockConfiguration(inMemorySettings);

            // Act
            var result = EnvironmentalVariablesUtils.GetZivraApiUrl();

            // Assert
            Assert.Equal("https://api.zivra.com", result);
        }

        [Fact]
        public void GetZivraWebsocketUrl_ShouldReturnCorrectValue()
        {
            // Arrange: Mock configuration
            var inMemorySettings = new Dictionary<string, string>
            {
                { "ZIVRA_BACKEND_WEBSOCKET_URL", "wss://ws.zivra.com" }
            };
            SetupMockConfiguration(inMemorySettings);

            // Act
            var result = EnvironmentalVariablesUtils.GetZivraWebsocketUrl();

            // Assert
            Assert.Equal("wss://ws.zivra.com", result);
        }

        [Fact]
        public void GetEnvironmentVariable_ShouldThrowException_WhenKeyDoesNotExist()
        {
            // Arrange: Mock configuration with no relevant key
            var inMemorySettings = new Dictionary<string, string>();
            SetupMockConfiguration(inMemorySettings);

            // Act & Assert
            var exception = Assert.Throws<TargetInvocationException>(() =>
            {
                var method = typeof(EnvironmentalVariablesUtils).GetMethod("GetEnvironmentVariable", BindingFlags.NonPublic | BindingFlags.Static);
                method?.Invoke(null, new object[] { "NON_EXISTENT_KEY" });
            });

            // Extract the inner exception and assert on it
            Assert.IsType<ArgumentException>(exception.InnerException);
            Assert.Contains("NON_EXISTENT_KEY does not exist", exception.InnerException?.Message);
        }

        [Fact]
        public void GetEnvironmentVariable_ShouldThrowException_WhenValueIsEmpty()
        {
            // Arrange: Mock configuration with an empty value
            var inMemorySettings = new Dictionary<string, string>
            {
                { "ZIVRA_BACKEND_URL", "" }
            };
            SetupMockConfiguration(inMemorySettings);

            // Act & Assert
            var exception = Assert.Throws<TargetInvocationException>(() =>
            {
                var method = typeof(EnvironmentalVariablesUtils).GetMethod("GetEnvironmentVariable", BindingFlags.NonPublic | BindingFlags.Static);
                method?.Invoke(null, new object[] { "ZIVRA_BACKEND_URL" });
            });

            // Extract the inner exception and assert on it
            Assert.IsType<ArgumentException>(exception.InnerException);
            Assert.Contains("ZIVRA_BACKEND_URL does not exist", exception.InnerException?.Message);
        }
    }
}
