
namespace ArqBase.Domain.Dto
{
    public class ResponseDto<T>
    {
        public bool Succeeded { get; set; }
        public string Message { get; set; } = string.Empty;        
        public T? Data { get; set; }
    }
}
