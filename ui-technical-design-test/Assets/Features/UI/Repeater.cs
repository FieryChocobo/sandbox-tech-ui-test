using System.Collections.Generic;
using UnityEngine;

namespace Features.UI
{
    public class Repeater : MonoBehaviour
    {
        public GameObject itemPrefab;

        private List<GameObject> children = new List<GameObject>();

        public T AddItem<T>()
        {
            GameObject newItem = Instantiate(itemPrefab, this.transform);
            newItem.name = itemPrefab.name + "_" + this.children.Count;
            this.children.Add(newItem);

            return newItem.GetComponent<T>();
        }

        [ContextMenu("AddItem")]
        private void AddItem()
        {
            this.AddItem<RectTransform>();
        }

        [ContextMenu("Clear")]
        public void Clear()
        {
            foreach (GameObject child in this.children)
            {
#if UNITY_EDITOR
                DestroyImmediate(child);
#else
                Destroy(child);
#endif
            }
            this.children.Clear();
        }

        public bool TryGetItem<T>(int index, out T item) where T : class
        {
            item = null;
            if (index < 0 || index >= children.Count)
            {
                return false;
            }

            item = children[index].GetComponent<T>();
            return true;
        }
    }
}
