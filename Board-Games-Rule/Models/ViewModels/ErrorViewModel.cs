namespace Board_Games_Rule.Models.ViewModels
{
    public sealed class ErrorViewModel
    {
        public string? RequestId { get; init; }

        public string? Message { get; init; }

        public bool ShowRequestId => !string.IsNullOrWhiteSpace(RequestId);
    }
}
