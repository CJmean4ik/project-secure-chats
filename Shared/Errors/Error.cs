namespace Shared.Domain.Errors;

public class Error
{
    private readonly Dictionary<string, string[]> _fields ;
    
    public string Message { get; }
    public string Detail  { get; }
    public ErrorType Type { get; }

    public IReadOnlyDictionary<string, string[]> Fields => _fields;

    public Error(string message, string detail, ErrorType type)
    {
        Message = message;
        Detail = detail;
        Type = type;
        _fields =  new Dictionary<string, string[]>();
        
        if(type == ErrorType.Validation && _fields.Count == 0)
            throw new InvalidOperationException($"Неможливо отримати экземпляр помилки, коли в неї тип {type.ToString()} і результат валідації пустий");
    }
    
    public void AddField(string key, params string[] values) => _fields.Add(key, values);
    public void AddField(string key, params IEnumerable<string> values) => _fields.Add(key, values.ToArray());
}