using System.Collections.Generic;

// İkili yığın (min-heap) öncelik kuyruğu. A* her adımda en düşük f değerli hücreyi ister:
// listede aramak O(n), yığında O(log n) sürer. Kök her zaman en küçük önceliktir.
public class BinaryHeap<T>
{
    private readonly List<(T item, float priority)> items = new List<(T, float)>();
    public int Count => items.Count;
    public void Clear() => items.Clear();

    public void Push(T item, float priority)
    {
        items.Add((item, priority));
        int i = items.Count - 1;
        while (i > 0) // yukarı taşı: babasından küçükse yer değiştir
        {
            int parent = (i - 1) / 2;
            if (items[parent].priority <= items[i].priority) break;
            (items[parent], items[i]) = (items[i], items[parent]);
            i = parent;
        }
    }

    public T Pop()
    {
        T result = items[0].item;
        int last = items.Count - 1;
        items[0] = items[last];
        items.RemoveAt(last);
        int i = 0;
        while (true) // aşağı taşı: küçük çocuğuyla yer değiştir
        {
            int left = i * 2 + 1, right = left + 1, smallest = i;
            if (left < items.Count && items[left].priority < items[smallest].priority) smallest = left;
            if (right < items.Count && items[right].priority < items[smallest].priority) smallest = right;
            if (smallest == i) return result;
            (items[smallest], items[i]) = (items[i], items[smallest]);
            i = smallest;
        }
    }
}
