using System.Collections.Generic;
using UnityEngine;

// Nesne havuzu: mermi ve parçacık gibi sık üretilen objeleri yok edip yeniden yaratmak yerine saklar.
// Böylece çöp toplayıcı (GC) takılmaları olmaz. Havuz sahneye aittir; sahne değişince kendiliğinden temizlenir.
public static class PrefabPool
{
    private static readonly Dictionary<int, Stack<Component>> Free = new Dictionary<int, Stack<Component>>();
    private static readonly Dictionary<Component, int> Owner = new Dictionary<Component, int>();
    private static Transform root;

    public static T Get<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
    {
        if (root == null) // yeni sahne: eski kayıtlar geçersiz
        {
            Free.Clear();
            Owner.Clear();
            root = new GameObject("Pool").transform;
        }
        int key = prefab.GetInstanceID();
        if (!Free.TryGetValue(key, out Stack<Component> stack)) Free[key] = stack = new Stack<Component>();
        while (stack.Count > 0)
        {
            var reused = (T)stack.Pop();
            if (reused == null) continue;
            reused.transform.SetPositionAndRotation(position, rotation);
            reused.gameObject.SetActive(true);
            return reused;
        }
        T created = Object.Instantiate(prefab, position, rotation, root);
        Owner[created] = key;
        return created;
    }

    public static void Release(Component instance)
    {
        if (instance == null) return;
        if (!Owner.TryGetValue(instance, out int key)) { Object.Destroy(instance.gameObject); return; }
        if (!instance.gameObject.activeSelf) return; // zaten havuzda
        instance.gameObject.SetActive(false);
        Free[key].Push(instance);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { Free.Clear(); Owner.Clear(); root = null; }
}
