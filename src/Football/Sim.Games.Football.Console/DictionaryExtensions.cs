namespace Football.Sim;

public static class DictionaryExtensions
{
    public static void IncrementValueOrDefault<T>(this Dictionary<T, int> dict, T key)
    {
        if (dict.ContainsKey(key))
        {
            dict[key]++;
        }
        else
        {
            dict.Add(key, 1);
        }
    }
}
