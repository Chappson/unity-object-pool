using System;
using MonsterLove.Collections;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Unity Object Pool - Demo ===");
        Console.WriteLine();

        Console.WriteLine("1. Creating ObjectPool<string> with initial size 3...");
        int created = 0;
        var pool = new ObjectPool<string>(() =>
        {
            created++;
            return $"Item_{created}";
        }, 3);

        Console.WriteLine($"   Pool created. Count: {pool.Count}, Used: {pool.CountUsedItems}");
        Console.WriteLine();

        Console.WriteLine("2. Getting items from the pool...");
        var item1 = pool.GetItem();
        var item2 = pool.GetItem();
        var item3 = pool.GetItem();
        Console.WriteLine($"   Got: {item1}, {item2}, {item3}");
        Console.WriteLine($"   Count: {pool.Count}, Used: {pool.CountUsedItems}");
        Console.WriteLine();

        Console.WriteLine("3. Releasing item back to pool...");
        pool.ReleaseItem(item2);
        Console.WriteLine($"   Released: {item2}");
        Console.WriteLine($"   Count: {pool.Count}, Used: {pool.CountUsedItems}");
        Console.WriteLine();

        Console.WriteLine("4. Getting another item (should reuse released one)...");
        var item4 = pool.GetItem();
        Console.WriteLine($"   Got: {item4}");
        Console.WriteLine($"   Count: {pool.Count}, Used: {pool.CountUsedItems}");
        Console.WriteLine();

        Console.WriteLine("5. Exhausting pool triggers dynamic growth...");
        var item5 = pool.GetItem();
        Console.WriteLine($"   Got: {item5} (new allocation)");
        Console.WriteLine($"   Count: {pool.Count}, Used: {pool.CountUsedItems}");
        Console.WriteLine();

        Console.WriteLine("6. Testing ObjectPoolContainer<T> directly...");
        var container = new ObjectPoolContainer<int>();
        container.Item = 42;
        Console.WriteLine($"   Container Item: {container.Item}, Used: {container.Used}");
        container.Consume();
        Console.WriteLine($"   After Consume - Used: {container.Used}");
        container.Release();
        Console.WriteLine($"   After Release - Used: {container.Used}");
        Console.WriteLine();

        Console.WriteLine("=== Demo Complete ===");
    }
}
