using System.Collections.Generic;
using UnityEngine;

public class PickupRandomizer : MonoBehaviour
{
    private void Start()
    {
        var pickups = new List<Transform>();
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child.name.StartsWith("Pickup_")) pickups.Add(child);
        }

        var positions = new List<Vector3>();
        float[] coords = { -7f, -4.2f, -1.4f, 1.4f, 4.2f, 7f };
        foreach (float x in coords)
        foreach (float z in coords)
        {
            if (x * x + z * z < 6.25f) continue;
            if (new Vector2(x, z + 7f).sqrMagnitude < 9f) continue;
            positions.Add(new Vector3(x, 0.72f, z));
        }

        for (int i = positions.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            Vector3 swap = positions[i];
            positions[i] = positions[j];
            positions[j] = swap;
        }
        for (int i = 0; i < pickups.Count && i < positions.Count; i++)
            pickups[i].position = positions[i];
    }
}
