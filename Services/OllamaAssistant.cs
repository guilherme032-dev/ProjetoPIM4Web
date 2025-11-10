using OllamaSharp;
using OllamaSharp.Models;
using System;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoPIM4Web.Services
{
    public class OllamaAssistant
    {
        private readonly OllamaApiClient _client;
        private readonly string _model = "llama3.2"; // Modelo padrão, alterado conforme solicitação
        private readonly string _systemMessage = "Você é um assistente de suporte técnico. Sua função é analisar a descrição do problema fornecida pelo usuário e sugerir uma solução inicial ou categorizar o chamado. Responda de forma concisa e útil.";

        // Construtor usando Uri (forma compatível com as versões do OllamaSharp)
        public OllamaAssistant(string ollamaHost = "http://localhost:11434")
        {
            var uri = new Uri(ollamaHost);
            _client = new OllamaApiClient(uri);
            // Define o modelo selecionado no cliente (opcional)
            _client.SelectedModel = _model;
        }

        public async Task<string> GetAssistanceAsync(string userMessage)
        {
            var request = new GenerateRequest
            {
                Model = _model,
                Prompt = userMessage,
                System = _systemMessage,
                Stream = false // Não usar stream para simplificar a resposta
            };

            try
            {
                var sb = new StringBuilder();

                // GenerateAsync retorna um IAsyncEnumerable de partes
                await foreach (var part in _client.GenerateAsync(request))
                {
                    if (part?.Response != null)
                        sb.Append(part.Response);
                }

                var result = sb.ToString();
                if (string.IsNullOrWhiteSpace(result))
                    return "O assistente retornou uma resposta vazia.";
                return result;
            }
            catch (Exception ex)
            {

                // Mensagem de erro útil para o usuário
                return $"Erro ao conectar com o assistente de IA (Ollama): {ex.Message}. Verifique se o servidor Ollama está em execução e se o modelo '{_model}' está instalado.";
            }
        }
    }
}
    

