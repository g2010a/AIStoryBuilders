namespace AIStoryBuilders.AI
{
    public static class AIProviderConfig
    {
        public const string OpenAI = "OpenAI";
        public const string AzureOpenAI = "Azure OpenAI";
        public const string OpenRouter = "OpenRouter";
        public const string EURouter = "EURouter";
        public const string Requesty = "Requesty";
        public const string OpenAICompatible = "OpenAI Compatible";

        public static readonly List<string> AllProviders = new()
        {
            OpenAI, AzureOpenAI, OpenRouter, EURouter, Requesty, OpenAICompatible
        };

        public static bool IsOpenAICompatibleProvider(string aiType)
        {
            return aiType == OpenRouter
                || aiType == EURouter
                || aiType == Requesty
                || aiType == OpenAICompatible;
        }

        public static bool UsesCustomEndpoint(string aiType)
        {
            return aiType == AzureOpenAI || IsOpenAICompatibleProvider(aiType);
        }

        public static bool SupportsModelListing(string aiType)
        {
            return aiType == OpenAI || IsOpenAICompatibleProvider(aiType);
        }

        public static bool SupportsFineTuning(string aiType)
        {
            return aiType == OpenAI;
        }

        public static string GetDefaultEndpoint(string aiType) => aiType switch
        {
            OpenRouter => "https://openrouter.ai/api/v1",
            EURouter => "https://api.eurouter.ai/api/v1",
            Requesty => "https://router.requesty.ai/v1",
            _ => ""
        };

        public static string GetDefaultModel(string aiType) => aiType switch
        {
            OpenAI => "gpt-5-mini",
            OpenRouter => "openai/gpt-5-mini",
            EURouter => "mistralai/mistral-small-3.2-24b-instruct",
            Requesty => "openai/gpt-5-mini",
            _ => ""
        };

        public static string GetDefaultEmbeddingModel(string aiType) => aiType switch
        {
            OpenAI => "text-embedding-3-small",
            AzureOpenAI => "text-embedding-3-small",
            OpenRouter => "openai/text-embedding-3-small",
            EURouter => "mistralai/mistral-embed",
            Requesty => "openai/text-embedding-3-small",
            _ => ""
        };

        public static string GetExampleModelPlaceholder(string aiType) => aiType switch
        {
            OpenAI => "e.g. gpt-5-mini, gpt-4o, gpt-4o-mini",
            OpenRouter => "e.g. openai/gpt-5-mini, anthropic/claude-sonnet-4, google/gemini-2.5-flash",
            EURouter => "e.g. deepseek-v3, claude-3.7-sonnet, mistral-large",
            Requesty => "e.g. openai/gpt-5-mini, anthropic/claude-sonnet-4, google/gemini-2.5-flash",
            _ => ""
        };

        public static string GetExampleEmbeddingPlaceholder(string aiType) => aiType switch
        {
            OpenAI => "e.g. text-embedding-3-small, text-embedding-3-large",
            AzureOpenAI => "e.g. text-embedding-3-small, text-embedding-3-large",
            OpenRouter => "e.g. openai/text-embedding-3-small, openai/text-embedding-3-large",
            EURouter => "e.g. mistral-embed, bge-m3, cohere-embed-v4",
            Requesty => "e.g. openai/text-embedding-3-small, openai/text-embedding-3-large",
            _ => ""
        };

        public static string GetApiKeyUrl(string aiType) => aiType switch
        {
            OpenAI => "https://platform.openai.com/account/api-keys",
            AzureOpenAI => "https://learn.microsoft.com/en-us/azure/ai-services/openai/how-to/create-resource?pivots=web-portal",
            OpenRouter => "https://openrouter.ai/settings/keys",
            EURouter => "https://www.eurouter.ai/dashboard",
            Requesty => "https://app.requesty.ai",
            _ => ""
        };

        public static string GetProviderDisplayLabel(string aiType) => aiType switch
        {
            OpenAI => "OpenAI",
            AzureOpenAI => "Azure OpenAI",
            OpenRouter => "OpenRouter",
            EURouter => "EURouter",
            Requesty => "Requesty",
            OpenAICompatible => "OpenAI Compatible",
            _ => aiType
        };

        public static bool ValidateApiKey(string aiType, string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                return false;

            if (aiType == OpenAI)
                return apiKey.StartsWith("sk-");

            return true;
        }

        public static string GetModelsPageUrl(string aiType) => aiType switch
        {
            OpenAI => "https://platform.openai.com/docs/models",
            AzureOpenAI => "https://learn.microsoft.com/en-us/azure/ai-services/openai/concepts/models",
            OpenRouter => "https://openrouter.ai/models",
            EURouter => "https://www.eurouter.ai/models",
            Requesty => "https://www.requesty.ai/solution/llm-routing/models",
            _ => ""
        };
    }
}
