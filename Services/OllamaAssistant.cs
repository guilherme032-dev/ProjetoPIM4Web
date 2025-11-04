// /home/ubuntu/upload/OllamaAssistant.cs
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
        private readonly string _model = "llama2"; // Modelo padrão, pode ser configurado
        private readonly string _systemMessage = "Você é um assistente de helpdesk amigável e prestativo, integrado a um sistema de Helpdesk ASP.NET Core MVC. Sua função é auxiliar o usuário a entender o funcionamento do sistema, tirar dúvidas sobre a navegação e ajudar a formular uma solicitação de chamado clara e completa. Mantenha as respostas concisas e focadas no contexto do Helpdesk. Se o usuário pedir para criar um chamado, instrua-o a preencher o formulário na tela.";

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
                Stream = false // se quiser streaming, coloque true e trate o IAsyncEnumerable
            };

            try
            {
                var sb = new StringBuilder();

                // GenerateAsync ou Generate(...) retorna um IAsyncEnumerable de partes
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
                return $"Erro ao conectar com o assistente de IA (Ollama): {ex.Message}. Verifique se o servidor Ollama está em execução e se o modelo '{_model}' está instalado.";
            }
        }
    }
}
