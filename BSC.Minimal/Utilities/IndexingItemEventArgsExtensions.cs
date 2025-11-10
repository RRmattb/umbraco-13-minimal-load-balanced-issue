using Examine;

namespace BSC.Minimal.Utilities;

public static class IndexingItemEventArgsExtensions
{
    public static void AddValue(this IndexingItemEventArgs e, string key, object value)
    {
        var updatedValues = e.ValueSet.Values.ToDictionary(x => x.Key, x => x.Value.ToList());
        updatedValues.Add(key, new List<object> { value });
        e.SetValues(updatedValues.ToDictionary(x => x.Key, x => (IEnumerable<object>)x.Value));
    }
}