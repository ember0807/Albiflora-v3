namespace Albiflora.API.Models
{
    public class ErrorResponse
    {
        public string Message { get; set; }
        public string? Detail { get; set; } // Будет null в проде
        public string? ReferenceId { get; set; } // Будет null в деве
    }
}