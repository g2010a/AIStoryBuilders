using AIStoryBuilders.AI;
using Xunit;

namespace AIStoryBuilders.Tests
{
    public class AIProviderConfigTests
    {
        [Theory]
        [InlineData("OpenRouter", true)]
        [InlineData("EURouter", true)]
        [InlineData("Requesty", true)]
        [InlineData("OpenAI Compatible", true)]
        [InlineData("OpenAI", false)]
        [InlineData("Azure OpenAI", false)]
        [InlineData("", false)]
        public void IsOpenAICompatibleProvider_ReturnsExpected(string aiType, bool expected)
        {
            Assert.Equal(expected, AIProviderConfig.IsOpenAICompatibleProvider(aiType));
        }

        [Theory]
        [InlineData("Azure OpenAI", true)]
        [InlineData("OpenRouter", true)]
        [InlineData("EURouter", true)]
        [InlineData("Requesty", true)]
        [InlineData("OpenAI Compatible", true)]
        [InlineData("OpenAI", false)]
        public void UsesCustomEndpoint_ReturnsExpected(string aiType, bool expected)
        {
            Assert.Equal(expected, AIProviderConfig.UsesCustomEndpoint(aiType));
        }

        [Theory]
        [InlineData("OpenAI", true)]
        [InlineData("Azure OpenAI", false)]
        [InlineData("OpenRouter", true)]
        [InlineData("EURouter", true)]
        [InlineData("Requesty", true)]
        [InlineData("OpenAI Compatible", true)]
        public void SupportsModelListing_ReturnsExpected(string aiType, bool expected)
        {
            Assert.Equal(expected, AIProviderConfig.SupportsModelListing(aiType));
        }

        [Theory]
        [InlineData("OpenAI", true)]
        [InlineData("OpenRouter", false)]
        [InlineData("Azure OpenAI", false)]
        public void SupportsFineTuning_ReturnsExpected(string aiType, bool expected)
        {
            Assert.Equal(expected, AIProviderConfig.SupportsFineTuning(aiType));
        }

        [Theory]
        [InlineData("OpenRouter", "https://openrouter.ai/api/v1")]
        [InlineData("EURouter", "https://api.eurouter.ai/api/v1")]
        [InlineData("Requesty", "https://router.requesty.ai/v1")]
        [InlineData("OpenAI", "")]
        [InlineData("OpenAI Compatible", "")]
        public void GetDefaultEndpoint_ReturnsExpectedUrl(string aiType, string expected)
        {
            Assert.Equal(expected, AIProviderConfig.GetDefaultEndpoint(aiType));
        }

        [Fact]
        public void GetDefaultModel_NamedPresets_ReturnNonEmpty()
        {
            Assert.NotEmpty(AIProviderConfig.GetDefaultModel("OpenAI"));
            Assert.NotEmpty(AIProviderConfig.GetDefaultModel("OpenRouter"));
            Assert.NotEmpty(AIProviderConfig.GetDefaultModel("EURouter"));
            Assert.NotEmpty(AIProviderConfig.GetDefaultModel("Requesty"));
        }

        [Fact]
        public void GetDefaultModel_GenericCompatible_ReturnsEmpty()
        {
            Assert.Empty(AIProviderConfig.GetDefaultModel("OpenAI Compatible"));
        }

        [Fact]
        public void GetDefaultEmbeddingModel_NamedPresets_ReturnNonEmpty()
        {
            Assert.NotEmpty(AIProviderConfig.GetDefaultEmbeddingModel("OpenAI"));
            Assert.NotEmpty(AIProviderConfig.GetDefaultEmbeddingModel("OpenRouter"));
            Assert.NotEmpty(AIProviderConfig.GetDefaultEmbeddingModel("EURouter"));
            Assert.NotEmpty(AIProviderConfig.GetDefaultEmbeddingModel("Requesty"));
        }

        [Fact]
        public void GetApiKeyUrl_AllNamedProviders_ReturnNonEmpty()
        {
            Assert.NotEmpty(AIProviderConfig.GetApiKeyUrl("OpenAI"));
            Assert.NotEmpty(AIProviderConfig.GetApiKeyUrl("Azure OpenAI"));
            Assert.NotEmpty(AIProviderConfig.GetApiKeyUrl("OpenRouter"));
            Assert.NotEmpty(AIProviderConfig.GetApiKeyUrl("EURouter"));
            Assert.NotEmpty(AIProviderConfig.GetApiKeyUrl("Requesty"));
        }

        [Fact]
        public void GetApiKeyUrl_GenericCompatible_ReturnsEmpty()
        {
            Assert.Empty(AIProviderConfig.GetApiKeyUrl("OpenAI Compatible"));
        }

        [Theory]
        [InlineData("OpenAI", "sk-abc123", true)]
        [InlineData("OpenAI", "not-valid", false)]
        [InlineData("OpenAI", "", false)]
        [InlineData("OpenRouter", "anything-goes", true)]
        [InlineData("EURouter", "eur_something", true)]
        [InlineData("Requesty", "req_key", true)]
        [InlineData("OpenAI Compatible", "custom-key", true)]
        [InlineData("Azure OpenAI", "azure-key", true)]
        [InlineData("OpenRouter", "", false)]
        public void ValidateApiKey_ReturnsExpected(string aiType, string apiKey, bool expected)
        {
            Assert.Equal(expected, AIProviderConfig.ValidateApiKey(aiType, apiKey));
        }

        [Fact]
        public void AllProviders_ContainsAllExpectedTypes()
        {
            Assert.Contains("OpenAI", AIProviderConfig.AllProviders);
            Assert.Contains("Azure OpenAI", AIProviderConfig.AllProviders);
            Assert.Contains("OpenRouter", AIProviderConfig.AllProviders);
            Assert.Contains("EURouter", AIProviderConfig.AllProviders);
            Assert.Contains("Requesty", AIProviderConfig.AllProviders);
            Assert.Contains("OpenAI Compatible", AIProviderConfig.AllProviders);
            Assert.Equal(6, AIProviderConfig.AllProviders.Count);
        }

        [Fact]
        public void Constants_MatchExpectedStrings()
        {
            Assert.Equal("OpenAI", AIProviderConfig.OpenAI);
            Assert.Equal("Azure OpenAI", AIProviderConfig.AzureOpenAI);
            Assert.Equal("OpenRouter", AIProviderConfig.OpenRouter);
            Assert.Equal("EURouter", AIProviderConfig.EURouter);
            Assert.Equal("Requesty", AIProviderConfig.Requesty);
            Assert.Equal("OpenAI Compatible", AIProviderConfig.OpenAICompatible);
        }
    }
}
