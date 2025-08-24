
public class Range<T> where T : IComparable<T>
{
    public T Min { get; private set; }
    public T Max { get; private set; }

    public Range(T min, T max)
    {
        if (min.CompareTo(max) > 0)
            throw new ArgumentException("Minimum value cannot be greater than maximum value");

        Min = min;
        Max = max;
    }

    public bool IsInRange(T value)
    {
        return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
    }

    public double Length()
    {
        double minValue = Convert.ToDouble(Min);
        double maxValue = Convert.ToDouble(Max);
        return maxValue - minValue;
    }
}

public static class NumberFilter
{
    public static List<int> GetEvenNumbers(List<int> numbers)
    {
        return numbers.Where(n => n % 2 == 0).ToList();
    }
}

public class FixedSizeList<T>
{
    private T[] items;
    private int count = 0;

    public FixedSizeList(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentException("Capacity must be greater than 0");

        items = new T[capacity];
    }

    public void Add(T item)
    {
        if (count >= items.Length)
            throw new InvalidOperationException("List is full! Cannot add more items.");

        items[count] = item;
        count++;
    }

    public T Get(int index)
    {
        if (index < 0 || index >= count)
            throw new IndexOutOfRangeException("Invalid index.");

        return items[index];
    }
}

public static class StringHelper
{
    public static int FirstNonRepeatedCharIndex(string input)
    {
        Dictionary<char, int> charCount = new Dictionary<char, int>();

        foreach (char c in input)
        {
            if (charCount.ContainsKey(c))
                charCount[c]++;
            else
                charCount[c] = 1;
        }

        for (int i = 0; i < input.Length; i++)
        {
            if (charCount[input[i]] == 1)
                return i;
        }

        return -1;
    }
}

Range<int> range = new(10, 20);
Console.WriteLine("Is 15 in range? " + range.IsInRange(15));
Console.WriteLine("Range length: " + range.Length());

List<int> nums = new List<int> { 1, 2, 3, 4, 5, 6 };
List<int> evens = NumberFilter.GetEvenNumbers(nums);
Console.WriteLine("Even numbers: " + string.Join(", ", evens));


FixedSizeList<string> fixedList = new FixedSizeList<string>(2);
fixedList.Add("Hello");
fixedList.Add("World");
Console.WriteLine("Second item: " + fixedList.Get(1));


string test = "swiss";
int index = StringHelper.FirstNonRepeatedCharIndex(test);
Console.WriteLine("First non-repeated char index: " + index);
