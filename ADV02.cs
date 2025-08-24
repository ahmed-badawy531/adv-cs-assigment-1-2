using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;


class Program
{
    public static void OptimizedBubbleSort(int[] arr)
    {
        int n = arr.Length;
        bool swapped;
        for (int i = 0; i < n - 1; i++)
        {
            swapped = false;
            for (int j = 0; j < n - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                    swapped = true;
                }
            }
            if (!swapped) break;
        }
    }

    public static void ReverseArrayList(ArrayList list)
    {
        int start = 0, end = list.Count - 1;
        while (start < end)
        {
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            object temp = list[start];
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
            list[start] = list[end];
            list[end] = temp;
            start++;
            end--;
        }
    }

    public static void CountGreaterThan(int[] arr, int x)
    {
        int count = arr.Count(num => num > x);
        Console.WriteLine(count);
    }

    public static void CheckPalindrome(int[] arr)
    {
        bool isPalindrome = true;
        for (int i = 0; i < arr.Length / 2; i++)
        {
            if (arr[i] != arr[arr.Length - i - 1])
            {
                isPalindrome = false;
                break;
            }
        }
        Console.WriteLine(isPalindrome ? "YES" : "NO");
    }

    public static void ReverseQueue(Queue<int> queue)
    {
        Stack<int> stack = new Stack<int>();
        while (queue.Count > 0)
            stack.Push(queue.Dequeue());
        while (stack.Count > 0)
            queue.Enqueue(stack.Pop());
    }

    public static void CheckBalancedParentheses(string input)
    {
        Stack<char> stack = new Stack<char>();
        Dictionary<char, char> pairs = new Dictionary<char, char>
            {
                {')', '('},
                {']', '['},
                {'}', '{'}
            };
        foreach (char ch in input)
        {
            if (pairs.Values.Contains(ch))
                stack.Push(ch);
            else if (pairs.ContainsKey(ch))
            {
                if (stack.Count == 0 || stack.Pop() != pairs[ch])
                {
                    Console.WriteLine("Not Balanced");
                    return;
                }
            }
        }
        Console.WriteLine(stack.Count == 0 ? "Balanced" : "Not Balanced");
    }

    public static int[] RemoveDuplicates(int[] arr)
    {
        return arr.Distinct().ToArray();
    }

    public static void RemoveOddNumbers(ArrayList list)
    {
        for (int i = list.Count - 1; i >= 0; i--)
        {
#pragma warning disable CS8605 // Unboxing a possibly null value.
            if ((int)list[i] % 2 != 0)
                list.RemoveAt(i);
#pragma warning restore CS8605 // Unboxing a possibly null value.
        }
    }

    public static void MixedQueue()
    {
        Queue<object> queue = new Queue<object>();
        queue.Enqueue(1);
        queue.Enqueue("Apple");
        queue.Enqueue(5.28);
        foreach (var item in queue)
            Console.WriteLine(item);
    }

    public static void SearchInStack(Stack<int> stack, int target)
    {
        int count = 0;
        bool found = false;
        while (stack.Count > 0)
        {
            count++;
            if (stack.Pop() == target)
            {
                found = true;
                Console.WriteLine($"Target was found successfully and the count = {count}");
                break;
            }
        }
        if (!found)
            Console.WriteLine("Target was not found");
    }

    public static List<int> Intersection(int[] arr1, int[] arr2)
    {
        Dictionary<int, int> freq = new Dictionary<int, int>();
        foreach (var num in arr1)
        {
            if (!freq.ContainsKey(num)) freq[num] = 0;
            freq[num]++;
        }
        List<int> result = new List<int>();
        foreach (var num in arr2)
        {
            if (freq.ContainsKey(num) && freq[num] > 0)
            {
                result.Add(num);
                freq[num]--;
            }
        }
        return result;
    }

    public static void FindSubListSum(List<int> list, int target)
    {
        for (int start = 0; start < list.Count; start++)
        {
            int sum = 0;
            for (int end = start; end < list.Count; end++)
            {
                sum += list[end];
                if (sum == target)
                {
                    Console.WriteLine("[" + string.Join(", ", list.GetRange(start, end - start + 1)) + "]");
                    return;
                }
            }
        }
        Console.WriteLine("No sublist found");
    }

    public static void ReverseFirstKElements(Queue<int> queue, int k)
    {
        Stack<int> stack = new Stack<int>();
        for (int i = 0; i < k; i++)
            stack.Push(queue.Dequeue());
        while (stack.Count > 0)
            queue.Enqueue(stack.Pop());
        int size = queue.Count;
        for (int i = 0; i < size - k; i++)
            queue.Enqueue(queue.Dequeue());
    }

    static void Main()
    {
        int[] arr = { 5, 2, 9, 1, 5, 6 };
        OptimizedBubbleSort(arr);
        Console.WriteLine("Sorted: " + string.Join(", ", arr));

        ArrayList list = new ArrayList() { 1, 2, 3, 4, 5 };
        ReverseArrayList(list);
        Console.WriteLine("Reversed ArrayList: " + string.Join(", ", list.ToArray()));

        int[] nums = { 11, 5, 3 };
        CountGreaterThan(nums, 5);

        CheckPalindrome(new int[] { 1, 3, 2, 3, 1 });

        Queue<int> q = new Queue<int>(new[] { 1, 2, 3, 4, 5 });
        ReverseQueue(q);
        Console.WriteLine("Reversed Queue: " + string.Join(", ", q));

        CheckBalancedParentheses("[()]{ }".Replace(" ", ""));

        Console.WriteLine("No duplicates: " + string.Join(", ", RemoveDuplicates(new int[] { 1, 2, 2, 3, 4, 4 })));

        ArrayList oddList = new ArrayList() { 1, 2, 3, 4, 5 };
        RemoveOddNumbers(oddList);
        Console.WriteLine("No odds: " + string.Join(", ", oddList.ToArray()));

        MixedQueue();

        Stack<int> s = new Stack<int>(new[] { 10, 20, 30, 40, 50 });
        SearchInStack(s, 30);

        var intersect = Intersection(new int[] { 1, 2, 3, 4, 4 }, new int[] { 10, 4, 4 });
        Console.WriteLine("Intersection: " + string.Join(", ", intersect));

        FindSubListSum(new List<int> { 1, 2, 3, 7, 5 }, 12);

        Queue<int> q2 = new Queue<int>(new[] { 1, 2, 3, 4, 5 });
        ReverseFirstKElements(q2, 3);
        Console.WriteLine("Reverse first K=3: " + string.Join(", ", q2));
    }
}
