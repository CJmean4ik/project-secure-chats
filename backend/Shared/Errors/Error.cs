using System.Text.Json;

namespace Shared.Errors;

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
    }

    public void AddField(string key, params string[] values)
    {
        if (_fields.ContainsKey(key))
        {
            _fields[key] = _fields[key].Concat(values).ToArray();
        }
        else
        {
            _fields.Add(key, values);
        }
    }
    public void AddField(string key, params IEnumerable<string> values) => _fields.Add(key, values.ToArray());
}