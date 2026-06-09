using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Part 2 end state + per-marker content.
// Each reference image maps to its own prefab by name. If a name has no match,
// m_FallbackPrefab spawns instead — missing mappings are visible, not silent.
[RequireComponent(typeof(ARTrackedImageManager))]
public class AnchoredImageSpawner : MonoBehaviour
{
    [Serializable]
    public struct MarkerEntry
    {
        public string markerName; // must match the Name field in the XRReferenceImageLibrary
        public GameObject prefab;
    }

    [SerializeField] MarkerEntry[] m_Markers;
    [SerializeField] GameObject m_FallbackPrefab; // assign the placeholder cube — used when no name matches
    [SerializeField] ARAnchorManager m_AnchorManager;

    ARTrackedImageManager m_ImageManager;
    readonly HashSet<TrackableId> m_Anchored = new();
    Dictionary<string, GameObject> m_PrefabMap;

    void Awake()
    {
        m_ImageManager = GetComponent<ARTrackedImageManager>();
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
        var library = m_ImageManager.referenceLibrary;
        if (library == null) return;
        for (int i = 0; i < library.count; i++)
            if (!m_PrefabMap.ContainsKey(library[i].name))
                Debug.LogWarning($"[AnchoredImageSpawner] '{library[i].name}' has no prefab mapped — fallback will be used.");
    }

    GameObject PrefabFor(ARTrackedImage image)
    {
        if (m_PrefabMap.TryGetValue(image.referenceImage.name, out var prefab))
            return prefab;
        Debug.LogWarning($"[AnchoredImageSpawner] No entry for '{image.referenceImage.name}' — using fallback.");
        return m_FallbackPrefab;
    }

    void OnEnable()  => m_ImageManager.trackablesChanged.AddListener(OnChanged);
    void OnDisable() => m_ImageManager.trackablesChanged.RemoveListener(OnChanged);

    void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (var image in args.added)
            TryAnchor(image);
        foreach (var image in args.updated)
            TryAnchor(image);
    }

    async void TryAnchor(ARTrackedImage image)
    {
        if (m_Anchored.Contains(image.trackableId)) return;
        if (image.trackingState != TrackingState.Tracking) return;

        m_Anchored.Add(image.trackableId);

        var pose = new Pose(image.transform.position, image.transform.rotation);
        var result = await m_AnchorManager.TryAddAnchorAsync(pose);

        if (!result.status.IsSuccess())
        {
            m_Anchored.Remove(image.trackableId);
            return;
        }

        var prefab = PrefabFor(image);
        if (prefab == null) return;

        var anchor = result.value;
        var content = Instantiate(prefab, anchor.transform.position, anchor.transform.rotation);
        content.transform.SetParent(anchor.transform, true);
    }
}
