using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Part 1 end state + per-marker content.
// Each reference image maps to its own prefab by name. If a name has no match,
// m_FallbackPrefab spawns instead — missing mappings are visible, not silent.
[RequireComponent(typeof(ARTrackedImageManager))]
public class TrackedImageSpawner : MonoBehaviour
{
    [Serializable]
    public struct MarkerEntry
    {
        public string markerName; // must match the Name field in the XRReferenceImageLibrary
        public GameObject prefab;
    }

    [SerializeField] MarkerEntry[] m_Markers;
    [SerializeField] GameObject m_FallbackPrefab; // assign the placeholder cube — used when no name matches

    ARTrackedImageManager m_Manager;
    readonly Dictionary<TrackableId, GameObject> m_Spawned = new();
    Dictionary<string, GameObject> m_PrefabMap;

    void Awake()
    {
        m_Manager = GetComponent<ARTrackedImageManager>();
        BuildMap();
    }

    void BuildMap()
    {
        m_PrefabMap = new Dictionary<string, GameObject>(m_Markers.Length);

        foreach (var entry in m_Markers)
        {
            if (string.IsNullOrEmpty(entry.markerName) || entry.prefab == null) continue;
            m_PrefabMap[entry.markerName] = entry.prefab;
        }

        // Warn at startup for every library entry that has no mapped prefab.
        var library = m_Manager.referenceLibrary;
        if (library == null) return;
        for (int i = 0; i < library.count; i++)
            if (!m_PrefabMap.ContainsKey(library[i].name))
                Debug.LogWarning($"[TrackedImageSpawner] '{library[i].name}' has no prefab mapped — fallback will be used.");
    }

    GameObject PrefabFor(ARTrackedImage image)
    {
        if (m_PrefabMap.TryGetValue(image.referenceImage.name, out var prefab))
            return prefab;
        Debug.LogWarning($"[TrackedImageSpawner] No entry for '{image.referenceImage.name}' — using fallback.");
        return m_FallbackPrefab;
    }

    void OnEnable()  => m_Manager.trackablesChanged.AddListener(OnChanged);
    void OnDisable() => m_Manager.trackablesChanged.RemoveListener(OnChanged);

    void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (var image in args.added)
        {
            var prefab = PrefabFor(image);
            if (prefab == null) continue;
            var go = Instantiate(prefab, image.transform.position, image.transform.rotation);
            m_Spawned[image.trackableId] = go;
        }

        foreach (var image in args.updated)
        {
            if (!m_Spawned.TryGetValue(image.trackableId, out var go)) continue;
            bool tracking = image.trackingState == TrackingState.Tracking;
            go.SetActive(tracking);
            if (tracking)
                go.transform.SetPositionAndRotation(image.transform.position, image.transform.rotation);
        }

        foreach (var removed in args.removed)
        {
            if (m_Spawned.Remove(removed.Key, out var go))
                Destroy(go);
        }
    }
}
