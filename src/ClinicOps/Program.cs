using System.ComponentModel;
using System.Text.Json.Serialization;
using ClinicOps.Application.Scheduling;
using ClinicOps.Assistant.Contracts;
using ClinicOps.Domain.Scheduling;
using ClinicOps.Infrastructure.Audit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

if (args.Contains("--booking-demo", StringComparer.OrdinalIgnoreCase))
{
	RunBookingSafetyDemo();
	return;
}

await RunSemanticKernelQuickStartAsync();

return;

static async Task RunSemanticKernelQuickStartAsync()
{
	var modelId = Environment.GetEnvironmentVariable("AZURE_OPENAI_MODEL_ID");
	var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT");
	var apiKey = Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY");

	if (string.IsNullOrWhiteSpace(modelId) || string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(apiKey))
	{
		Console.WriteLine("Semantic Kernel quick start is configured but missing Azure OpenAI environment variables.");
		Console.WriteLine("Set the following values and run again:");
		Console.WriteLine("  AZURE_OPENAI_MODEL_ID");
		Console.WriteLine("  AZURE_OPENAI_ENDPOINT");
		Console.WriteLine("  AZURE_OPENAI_API_KEY");
		Console.WriteLine("Or run the existing deterministic domain demo with: dotnet run -- --booking-demo");
		return;
	}

	var builder = Kernel.CreateBuilder().AddAzureOpenAIChatCompletion(modelId, endpoint, apiKey);
	builder.Services.AddLogging(services => services.AddConsole().SetMinimumLevel(LogLevel.Information));

	var kernel = builder.Build();
	var chatCompletionService = kernel.GetRequiredService<IChatCompletionService>();

	kernel.Plugins.AddFromType<LightsPlugin>("Lights");

	OpenAIPromptExecutionSettings executionSettings = new()
	{
		FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
	};

	var history = new ChatHistory();

	Console.WriteLine("Semantic Kernel quick-start chat is running.");
	Console.WriteLine("Try messages like: 'Please toggle the table lamp'.");
	Console.WriteLine("Type 'exit' to quit.");

	while (true)
	{
		Console.Write("User > ");
		var userInput = Console.ReadLine();

		if (string.IsNullOrWhiteSpace(userInput) || userInput.Equals("exit", StringComparison.OrdinalIgnoreCase))
		{
			break;
		}

		history.AddUserMessage(userInput);

		var result = await chatCompletionService.GetChatMessageContentAsync(
			history,
			executionSettings: executionSettings,
			kernel: kernel);

		var assistantText = result.Content ?? string.Empty;
		Console.WriteLine("Assistant > " + assistantText);
		history.AddMessage(result.Role, assistantText);
	}
}

static void RunBookingSafetyDemo()
{
	var repository = new InMemoryAppointmentRepository();
	var policy = new SchedulingPolicy();
	var audit = new InMemoryAuditSink();
	var bookingService = new BookingApplicationService(repository, policy, audit);
	var bookingTool = new BookingToolContract(bookingService);

	var nowUtc = DateTimeOffset.UtcNow;
	var doctorId = Guid.Parse("11111111-1111-1111-1111-111111111111");
	var patientOneId = Guid.Parse("22222222-2222-2222-2222-222222222222");
	var patientTwoId = Guid.Parse("33333333-3333-3333-3333-333333333333");

	var firstAttempt = bookingTool.BookAppointment(
		new BookAppointmentToolInput(
			DoctorId: doctorId,
			PatientId: patientOneId,
			ProcedureType: ProcedureType.Physiotherapy,
			RequestedStartUtc: nowUtc.AddDays(1).AddHours(2),
			CorrelationId: "corr-001"),
		nowUtc);

	var secondAttempt = bookingTool.BookAppointment(
		new BookAppointmentToolInput(
			DoctorId: doctorId,
			PatientId: patientTwoId,
			ProcedureType: ProcedureType.Physiotherapy,
			RequestedStartUtc: nowUtc.AddDays(1).AddHours(2),
			CorrelationId: "corr-002"),
		nowUtc);

	Console.WriteLine($"First booking: {firstAttempt.Success} - {firstAttempt.Message}");
	Console.WriteLine($"Second booking: {secondAttempt.Success} - {secondAttempt.Message}");
	Console.WriteLine("Audit trail:");
	foreach (var evt in audit.Events)
	{
		Console.WriteLine(evt);
	}
}

public sealed class LightsPlugin
{
	private readonly List<LightModel> _lights = new()
	{
		new LightModel { Id = 1, Name = "Table Lamp", IsOn = false },
		new LightModel { Id = 2, Name = "Porch Light", IsOn = false },
		new LightModel { Id = 3, Name = "Chandelier", IsOn = true }
	};

	[KernelFunction("get_lights")]
	[Description("Gets a list of lights and their current state")]
	public Task<List<LightModel>> GetLightsAsync()
	{
		return Task.FromResult(_lights);
	}

	[KernelFunction("change_state")]
	[Description("Changes the state of a light")]
	public Task<LightModel?> ChangeStateAsync(int id, bool isOn)
	{
		var light = _lights.FirstOrDefault(x => x.Id == id);
		if (light is null)
		{
			return Task.FromResult<LightModel?>(null);
		}

		light.IsOn = isOn;
		return Task.FromResult<LightModel?>(light);
	}
}

public sealed class LightModel
{
	[JsonPropertyName("id")]
	public int Id { get; set; }

	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;

	[JsonPropertyName("is_on")]
	public bool? IsOn { get; set; }
}