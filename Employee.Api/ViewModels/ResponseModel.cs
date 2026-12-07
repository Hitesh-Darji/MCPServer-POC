namespace Employees.Api.ViewModels
{
    public class ResponseModel<T>
    {
        public T? Result { get; set; }
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? Error { get; set; }
    }
}
