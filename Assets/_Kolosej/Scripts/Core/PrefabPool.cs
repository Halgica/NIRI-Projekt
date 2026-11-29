using System.Collections.Generic;
using UnityEngine;

namespace Kolosej.Core
{
    /// <summary>
    /// Bazen instanci po prefabu. Objekti se ne uništavaju nego vraćaju i ponovno koriste,
    /// pa runde ne gomilaju memoriju i nema skokova zbog Instantiate/Destroy.
    /// Živi u sceni Arene i nestaje s njom.
    /// </summary>
    public class PrefabPool : MonoBehaviour
    {
        readonly Dictionary<GameObject, Stack<GameObject>> free = new Dictionary<GameObject, Stack<GameObject>>();
        readonly Dictionary<GameObject, GameObject> owner = new Dictionary<GameObject, GameObject>();
        int active;

        public int ActiveCount => active;

        public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
        {
            if (prefab == null) return null;
            if (!free.TryGetValue(prefab, out var stack))
            {
                stack = new Stack<GameObject>();
                free.Add(prefab, stack);
            }

            GameObject go = null;
            while (stack.Count > 0 && go == null) go = stack.Pop();
            if (go == null)
            {
                go = Instantiate(prefab, position, rotation, transform);
                owner[go] = prefab;
            }
            else
            {
                go.transform.SetPositionAndRotation(position, rotation);
            }
            go.SetActive(true);
            active++;
            return go;
        }

        public T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
        {
            if (prefab == null) return null;
            var go = Spawn(prefab.gameObject, position, rotation);
            return go.GetComponent<T>();
        }

        public void Despawn(GameObject instance)
        {
            if (instance == null || !instance.activeSelf) return;
            if (!owner.TryGetValue(instance, out var prefab))
            {
                Destroy(instance);
                return;
            }
            instance.SetActive(false);
            instance.transform.SetParent(transform, false);
            free[prefab].Push(instance);
            active--;
        }

        /// <summary>Unaprijed stvara instance da prvo korištenje ne uzrokuje skok.</summary>
        public void Prewarm(GameObject prefab, int count)
        {
            if (prefab == null) return;
            var list = new List<GameObject>(count);
            for (int i = 0; i < count; i++) list.Add(Spawn(prefab, transform.position, Quaternion.identity));
            foreach (var go in list) Despawn(go);
        }
    }
}
