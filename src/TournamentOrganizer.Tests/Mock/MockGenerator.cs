using System.Text;

public class MockGenerator
{
    private static Random random = new();

    private static readonly string[] Names = [
        "John", "Alice", "James", "Karl", "Vincent", "Barbara", "Charlotte"
    ];

    private static string RandomText(int wordCount)
    {
        StringBuilder builder = new();

        for (int i = 0; i < wordCount; i ++)
        {
            if (i % 5 == 0 && i != 0) builder.Append(".");
            if (i != 0) builder.Append(" ");

            int currLength = random.Next() % 5 + 5;

            for (int j = 0; j < currLength; j ++)
            {
                int letterIndex = random.Next() % 26;
                char curr = (char) (letterIndex + ((j == 0 && i % 5 == 0) ? 'A' : 'a'));

                builder.Append(curr);
            }
        }

        return builder.ToString();
    }

    public static T GenerateMockObject<T>() where T : class
    {
        T curr = (Activator.CreateInstance(typeof(T)) as T)!;

        foreach(var property in typeof(T).GetProperties())
        {
            object currValue = default!;

            if (property.PropertyType == typeof(DateTime))
            {
                currValue = DateTime.UtcNow;
            }
            else if (property.PropertyType == typeof(int))
            {
                currValue = random.Next();
            }
            else if (property.PropertyType == typeof(string))
            {
                if (property.Name.Contains("Id"))
                    currValue = Guid.NewGuid().ToString();
                else if (property.Name.Contains("Name"))
                    currValue = Names[random.Next() % Names.Length];
                else currValue = RandomText(random.Next() % 30 + 10);
            }

            if (currValue == default) continue;
            
            property.SetValue(curr, currValue);
        }

        foreach(var property in typeof(T).GetFields())
        {
            object currValue = default!;

            if (property.FieldType == typeof(DateTime))
            {
                currValue = DateTime.UtcNow;
            }
            else if (property.FieldType == typeof(int))
            {
                currValue = random.Next();
            }
            else if (property.FieldType == typeof(string))
            {
                if (property.Name.Contains("Id"))
                    currValue = Guid.NewGuid().ToString();
                else if (property.Name.Contains("Name"))
                    currValue = Names[random.Next() % Names.Length];
                else currValue = RandomText(random.Next() % 30 + 10);
            }

            if (currValue == default) continue;
            
            property.SetValue(curr, currValue);
        }

        return curr;
    }

    public static List<T> GenerateMockList<T>(int count) where T : class
    {
        List<T> generated = new();

        for (int i = 0; i < count; i ++)
            generated.Add(GenerateMockObject<T>());

        return generated;
    }
}