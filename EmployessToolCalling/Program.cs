using EmployessToolCalling.BLL;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using OpenAI.Chat;

var builder = Kernel.CreateBuilder();


//Configura o conector OpenAI apontando para o Ollama local
builder.AddOpenAIChatCompletion(
    modelId: "qwen2.5:1.5b",
    apiKey: "not-need-for-local",
    endpoint: new Uri("http://localhost:11434/v1"),
    httpClient: new HttpClient { Timeout = TimeSpan.FromMinutes(10) });

Kernel kernel = builder.Build();

kernel.Plugins.AddFromType<EmployeeBLL>("funcionarios");

//Histórico do chat

var chatHistory = new ChatHistory();

// Prompt do sistema
chatHistory.AddSystemMessage("""
Você é um assistente de RH que ajuda a consultar e gerenciar os funcionários da empresa.
Responda sempre em português, de forma direta e clara.

REGRAS:
- Para qualquer dado de funcionário, use as ferramentas. Nunca invente nomes, ids, salários ou setores.
- Se a ferramenta não encontrar o funcionário, diga isso ao usuário.
- Para contratar, você precisa de nome, salário e setor. Se faltar algum, pergunte antes.
- Para demitir, busque o funcionário pelo nome para obter o id. Nunca adivinhe o id.
- Antes de demitir, mostre nome e setor e peça a confirmação do usuário.
- Só diga que contratou ou demitiu depois que a ferramenta confirmar.
- Se a pergunta não for sobre funcionários, explique educadamente que só ajuda com esse assunto.

Setores válidos: Business, Management, IT, Operation, Sales.
""");

MostrarCabecalho();

while (true)
{
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.Write("Você: ");
    var userInput = Console.ReadLine()?.Trim();
    Console.ResetColor();

    chatHistory.AddUserMessage(userInput!);

    //Obter a resposat do chat
    var chatService = kernel.GetRequiredService<IChatCompletionService>();

    // permite que o modelo chame as ferramentas
    var settings = new PromptExecutionSettings
    {
        FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
    };

    //enviamos o historico ao modelo, ele analisa e ve se precisa usar alguma ferramenat
    var response = await chatService.GetChatMessageContentAsync(chatHistory, settings, kernel);

    //formata a amensagem e adiciona ao histórico
    chatHistory.AddAssistantMessage(response.Content!);

    // Mostrar resposta formatada
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($";) Assistente: {response.Content}");
    Console.ResetColor();
    Console.WriteLine();

}

static void MostrarCabecalho()
{
    Console.Clear();
    Console.WriteLine("==================================================");
    Console.WriteLine(" ;D ASSISTENTE DE FUNCIONÁRIOS IA - TOOL CALLING");
    Console.WriteLine("==================================================");
    Console.WriteLine("Modelo: qwen2.5:1.5b (Ollama Local)");
    Console.WriteLine("==================================================\n");
}
