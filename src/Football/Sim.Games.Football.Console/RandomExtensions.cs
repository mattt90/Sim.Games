namespace Football.Sim;

public static class RandomExtensions
{
    public static T? Pick<T>(this Random random, Dictionary<T, double> elementToProbability)
    {
        var totalProbability = elementToProbability.Values.Sum();
        var randomValue = random.NextDouble() * totalProbability;

        foreach (var keyValuePair in elementToProbability) 
        {
            if (randomValue < keyValuePair.Value)
            {
                return keyValuePair.Key;
            }

            randomValue -= keyValuePair.Value;
        }
        return default(T); 
    }

    public static List<List<T>> Divide<T>(this Random random, List<T> list, int count, int numberOfLists)
    {
        var mainList = new List<List<T>>();
        for (var j = 0; j < numberOfLists; j++)
        {
            var chosen = new List<T>();
            for (var i = 0; i < count; i++)
            {
                var selectedIndex = random.Next(0, list.Count - 1);
                chosen.Add(list[selectedIndex]);
                list.RemoveAt(selectedIndex);
            }
            mainList.Add(chosen);
        }
        return mainList;
    }
}
