using UnityEngine;

public class UnloadAsset : MonoBehaviour
{
    ResourceManager manager;

    private void Start()
    {
        manager = GetComponentInParent<ResourceManager>();
    }

    private void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Player"))
        {
            if (manager.prefabs.Count > 0)
            {
                manager.UnloadAsset();
            }
        }
    }
}
