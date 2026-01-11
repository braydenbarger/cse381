// CSE 381 REPL 1A
// C# Primer

public class Rectangle
{

    public float Width { get; set; }
    public float Height { get; set; }

    public Rectangle(float width, float height)
    {
        Width = width;
        Height = height;
    }

    public float Area()
    {
        return Width * Height;
    }
}

public static class Stats
{
    public static float Average(List<int> values)
    {
        return (float)values.Sum() / values.Count;
    }

    public static T Max<T>(List<T> values) where T : IComparable
    {
        if (values.Count == 0)
        {
            throw new Exception("Empty List");
        }
        var max_value = values[0];
        for (var i = 1; i < values.Count; i++)
        {
            if (values[i] > max_value)
            {
                max_value = values[i];
            }
            if (values[i] > max_value)
            {
                max_value = values[i];
            }
        }
        return max_value;
    }
}

public static class Program
{
        public static void Main(string[] args)
        {
            Console.WriteLine("Hello World");

            int x = 5;
            var y = 3.14;
            Console.WriteLine($"x = {x} y = {y} x+y = {x + y}");

            for (var i = 0; i < 10; i++)
            {
                Console.WriteLine(i);
            }

            foreach (var i in Enumerable.Range(0, 10))
            {
                Console.WriteLine(i);
            }

            var list = new List<int>();
            list.Add(10);
            list.Add(20);
            list.Add(30);

            foreach (var i in list)
            {
                Console.WriteLine(i);
            }


            Console.WriteLine($"First: {list[0]}");
            Console.WriteLine($"Last: {list[-1]}");

            var list2 = Enumerable.Range(10, 20);
            list2 = list2.Select(x => 2 * x);

            foreach (var i in list2)
            {
                Console.WriteLine(i);
            }
            var list3 = list2.ToList();
            Console.WriteLine($"First: {list3[0]}");

            var r = new Rectangle(3, 5);
            Console.WriteLine($"Area = {r.Area()}");

            r.Width = 10;
            Console.WriteLine($"Area = {r.Area()}");

            var list4 = new List<int> { 3, 1, 6, 5, 4, 0 };
            var avg4 = Stats.Average(list4);
            Console.WriteLine($"Avg: {avg4}");

            var max4 = Stats.Max(list4);
            Console.WriteLine($"Max: {max4}");

            var list5 = new List<string> { "dog", "cat" };
            var max5 = Stats.Max(list5);
            Console.WriteLine($"Max: {max5}");


            // Console.WriteLine(string.Join(", ", firstHalf));
            // Console.WriteLine(string.Join(", ", secondHalf));


            // Console.WriteLine(result);


            // Console.WriteLine(result);


            // Console.WriteLine(result);

        }
}