using AIStoryBuilders.Model;
using AIStoryBuilders.Models;
using AIStoryBuilders.Models.JSON;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using OpenAI.Files;
using OpenAI.FineTuning;
using OpenAI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace AIStoryBuilders.AI
{
    public partial class OrchestratorMethods
    {
        #region public async Task<List<AIStoryBuilderModel>> ListFineTunedModelsAsync()
        public async Task<List<AIStoryBuilderModel>> ListFineTunedModelsAsync()
        {
            string Organization = SettingsService.Organization;
            string ApiKey = SettingsService.ApiKey;

            // Fetch the list of models using the OpenAI API
            var fetcher = new OpenAiModelFetcher(ApiKey);
            var models = await fetcher.GetModelsAsync();

            List<AIStoryBuilderModel> colAIStoryBuilderModel = new List<AIStoryBuilderModel>();

            // Get the Model alias names from the database
            DatabaseService.LoadDatabase();
            var colDatabase = DatabaseService.colAIStoryBuildersDatabase;

            // Iterate through the fetched models
            foreach (var model in models.Data)
            {
                // Filter out models owned by "openai" or "system"
                if (!model.OwnedBy.Contains("openai")
                && !model.OwnedBy.Contains("system")
                && !model.Id.Contains("-step-"))
                {
                    AIStoryBuilderModel objAIStoryBuilderModel = new AIStoryBuilderModel();

                    objAIStoryBuilderModel.ModelId = model.Id;

                    var ModelName = colDatabase.Where(x => x.Key == model.Id).FirstOrDefault().Value;

                    if (ModelName != null)
                    {
                        objAIStoryBuilderModel.ModelName = ModelName;
                    }
                    else
                    {
                        objAIStoryBuilderModel.ModelName = model.Id;
                    }

                    colAIStoryBuilderModel.Add(objAIStoryBuilderModel);
                }
            }

            return colAIStoryBuilderModel;
        }
        #endregion

        public async Task<List<AIStoryBuilderModel>> ListChatModelsAsync(string aiType)
        {
            if (aiType == AIProviderConfig.OpenAI)
                return await ListOpenAIChatModelsAsync();
            if (AIProviderConfig.IsOpenAICompatibleProvider(aiType))
                return await ListRouterChatModelsAsync(aiType);
            return new List<AIStoryBuilderModel>();
        }

        private async Task<List<AIStoryBuilderModel>> ListOpenAIChatModelsAsync()
        {
            var fetcher = new OpenAiModelFetcher(SettingsService.ApiKey);
            var response = await fetcher.GetModelsAsync();
            var chat = response.Data
                .Where(m => !string.IsNullOrEmpty(m.Id) && !m.Id.Contains("embedding", StringComparison.OrdinalIgnoreCase))
                .Select(m => new AIStoryBuilderModel { ModelId = m.Id ?? "", ModelName = m.Id ?? "" })
                .OrderBy(m => m.ModelId)
                .ToList();
            var fineTuned = ExtractFineTunedModels(response);
            foreach (var ft in fineTuned.Where(ft => !chat.Any(c => c.ModelId == ft.ModelId)))
                chat.Add(ft);
            var defaultId = AIProviderConfig.GetDefaultModel(AIProviderConfig.OpenAI);
            var defaultFirst = chat.FirstOrDefault(c => c.ModelId == defaultId);
            if (defaultFirst != null && chat.Count > 1)
            {
                chat.Remove(defaultFirst);
                chat.Insert(0, defaultFirst);
            }
            return chat;
        }

        private List<AIStoryBuilderModel> ExtractFineTunedModels(OpenAiModelsResponse response)
        {
            DatabaseService.LoadDatabase();
            var colDatabase = DatabaseService.colAIStoryBuildersDatabase;

            return response.Data
                .Where(m => !m.OwnedBy.Contains("openai")
                    && !m.OwnedBy.Contains("system")
                    && !m.Id.Contains("-step-"))
                .Select(m => new AIStoryBuilderModel
                {
                    ModelId = m.Id,
                    ModelName = colDatabase.TryGetValue(m.Id, out var alias) ? alias : m.Id
                })
                .ToList();
        }

        private async Task<List<AIStoryBuilderModel>> ListRouterChatModelsAsync(string aiType)
        {
            var baseUrl = AIProviderConfig.GetDefaultEndpoint(aiType);
            if (string.IsNullOrEmpty(baseUrl))
                baseUrl = SettingsService.Endpoint;
            if (string.IsNullOrEmpty(baseUrl)) return new List<AIStoryBuilderModel>();
            var fetcher = new RouterModelsFetcher(baseUrl, SettingsService.ApiKey);
            var response = await fetcher.GetModelsAsync();
            if (response?.Data == null) return new List<AIStoryBuilderModel>();
            var defaultId = AIProviderConfig.GetDefaultModel(aiType);
            var list = response.Data
                .Where(m => !string.IsNullOrEmpty(m.Id))
                .Where(m => m.Architecture == null
                    || m.Architecture.OutputModalities?.Contains("text", StringComparer.OrdinalIgnoreCase) == true
                    || (m.Architecture.Modality != null
                        && m.Architecture.Modality.Contains("text", StringComparison.OrdinalIgnoreCase)
                        && !m.Architecture.Modality.Contains("embedding", StringComparison.OrdinalIgnoreCase)))
                .Select(m =>
                {
                    var pricing = RouterModelsFetcher.FormatPricing(m);
                    var name = string.IsNullOrEmpty(m.Name) ? (m.Id ?? "") : m.Name;
                    var modelName = string.IsNullOrEmpty(pricing) ? name : $"{name} — {pricing}";
                    return new AIStoryBuilderModel
                    {
                        ModelId = m.Id ?? "",
                        ModelName = modelName ?? "",
                        PricingDisplay = pricing
                    };
                })
                .OrderBy(m => m.ModelId)
                .ToList();
            var defaultFirst = list.FirstOrDefault(c => c.ModelId == defaultId);
            if (defaultFirst != null && list.Count > 1)
            {
                list.Remove(defaultFirst);
                list.Insert(0, defaultFirst);
            }
            return list;
        }

        public async Task<List<AIStoryBuilderModel>> ListEmbeddingModelsAsync(string aiType)
        {
            if (aiType == AIProviderConfig.OpenAI)
                return await ListOpenAIEmbeddingModelsAsync();
            if (AIProviderConfig.IsOpenAICompatibleProvider(aiType))
                return await ListRouterEmbeddingModelsAsync(aiType);
            return new List<AIStoryBuilderModel>();
        }

        private async Task<List<AIStoryBuilderModel>> ListOpenAIEmbeddingModelsAsync()
        {
            var fetcher = new OpenAiModelFetcher(SettingsService.ApiKey);
            var models = await fetcher.GetModelsAsync();
            return models.Data
                .Where(m => !string.IsNullOrEmpty(m.Id) && m.Id.Contains("embedding", StringComparison.OrdinalIgnoreCase))
                .Select(m => new AIStoryBuilderModel { ModelId = m.Id ?? "", ModelName = m.Id ?? "" })
                .OrderBy(m => m.ModelId)
                .ToList();
        }

        private async Task<List<AIStoryBuilderModel>> ListRouterEmbeddingModelsAsync(string aiType)
        {
            var baseUrl = AIProviderConfig.GetDefaultEndpoint(aiType);
            if (string.IsNullOrEmpty(baseUrl))
                baseUrl = SettingsService.Endpoint;
            if (string.IsNullOrEmpty(baseUrl)) return new List<AIStoryBuilderModel>();
            var fetcher = new RouterModelsFetcher(baseUrl, SettingsService.ApiKey);

            try
            {
                var response = await fetcher.GetEmbeddingModelsAsync();
                var list = ToEmbeddingModelList(response);
                if (list.Count > 0) return list;
            }
            catch { }

            try
            {
                var response = await fetcher.GetModelsAsync();
                var list = ToEmbeddingModelList(response);
                if (list.Count > 0) return list;
            }
            catch { }

            return new List<AIStoryBuilderModel>();
        }

        private static List<AIStoryBuilderModel> ToEmbeddingModelList(RouterModelsResponse response)
        {
            if (response?.Data == null) return new List<AIStoryBuilderModel>();
            return response.Data
                .Where(m => !string.IsNullOrEmpty(m.Id))
                .Where(m => (m.Architecture?.Modality != null && m.Architecture.Modality.IndexOf("embedding", StringComparison.OrdinalIgnoreCase) >= 0)
                    || (m.Id?.IndexOf("embed", StringComparison.OrdinalIgnoreCase) >= 0))
                .Select(m =>
                {
                    var pricing = RouterModelsFetcher.FormatPricing(m);
                    var name = string.IsNullOrEmpty(m.Name) ? (m.Id ?? "") : m.Name;
                    var modelName = string.IsNullOrEmpty(pricing) ? name : $"{name} — {pricing}";
                    return new AIStoryBuilderModel
                    {
                        ModelId = m.Id ?? "",
                        ModelName = modelName ?? "",
                        PricingDisplay = pricing
                    };
                })
                .OrderBy(m => m.ModelId)
                .ToList();
        }

        public async Task<List<AIStoryBuilderModel>> ListEmbeddingModelsAsync()
        {
            return await ListEmbeddingModelsAsync(SettingsService.AIType);
        }

        #region public async Task UpdateModelNameAsync(AIStoryBuilderModel paramaModel)
        public async Task UpdateModelNameAsync(AIStoryBuilderModel paramaModel)
        {
            // Get the Model alias names from the database
            DatabaseService.LoadDatabase();
            var colDatabase = DatabaseService.colAIStoryBuildersDatabase;

            // Create a new collection to store the updated model names
            Dictionary<string, string> colUpdatedDatabase = new Dictionary<string, string>();

            bool ModelExists = false;

            // Iterate through the existing database
            foreach (var item in colDatabase)
            {
                // If the model ID matches the provided model ID
                if (item.Key == paramaModel.ModelId)
                {
                    // Update the model name
                    colUpdatedDatabase.Add(paramaModel.ModelId, paramaModel.ModelName);
                    ModelExists = true;
                }
                else
                {
                    // Add the existing model name to the collection
                    colUpdatedDatabase.Add(item.Key, item.Value);
                }
            }

            if (!ModelExists)
            {
                // Add the new model name to the collection
                colUpdatedDatabase.Add(paramaModel.ModelId, paramaModel.ModelName);
            }

            // Save the updated collection to the database
            await DatabaseService.SaveDatabase(colUpdatedDatabase);
        }
        #endregion

        #region public async Task DeleteFineTuneModelAsync(AIStoryBuilderModel paramaModel)
        public async Task DeleteFineTuneModelAsync(AIStoryBuilderModel paramaModel)
        {
            // pull config
            var apiKey = SettingsService.ApiKey;
            var organization = SettingsService.Organization;

            // Delete the model via REST
            using var http = new HttpClient
            {
                BaseAddress = new Uri("https://api.openai.com/")
            };

            http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey);

            if (!string.IsNullOrWhiteSpace(organization))
                http.DefaultRequestHeaders.Add("OpenAI-Organization", organization);

            var deleteResponse = await http.DeleteAsync($"v1/models/{paramaModel.ModelId}");
            deleteResponse.EnsureSuccessStatusCode();

            // Remove any alias in the database

            // Get the Model alias names from the database
            DatabaseService.LoadDatabase();
            var colDatabase = DatabaseService.colAIStoryBuildersDatabase;

            // Create a new collection to store the updated model names
            Dictionary<string, string> colUpdatedDatabase = new Dictionary<string, string>();

            // Iterate through the existing database
            foreach (var item in colDatabase)
            {
                // Add all but the deleted one to the updated collection
                if (item.Key != paramaModel.ModelId)
                {
                    // Update the model name
                    colUpdatedDatabase.Add(item.Key, item.Value);
                }
            }

            // Save the updated collection to the database
            await DatabaseService.SaveDatabase(colUpdatedDatabase);
        }
        #endregion
    }
}
