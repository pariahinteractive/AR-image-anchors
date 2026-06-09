using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Part 1 end state (tag: p1-04-tracking-state).
// Spawns content on each detected marker, follows the marker while tracking is
// solid, hides it otherwise, and cleans up when the marker is removed.
//
// AF 6.0.6 notes:
//  - Subscribe to `trackablesChanged` (NOT the deprecated `trackedImagesChanged`).
//  - Event args are ARTrackablesChangedEventArgs<ARTrackedImage>.
//  - `removed` is a list of KeyValuePair<TrackableId, ARTrackedImage> — use `.Key`.
[RequireComponent(typeof(ARTrackedImageManager))]
public class TrackedImageSpawner : MonoBehaviour
{
    [SerializeField] GameObject m_ContentPrefab; // placeholder cube now; the 3D scan in the final build

    ARTrackedImageManager m_Manager;
    readonly Dictionary<TrackableId, GameObject> m_Spawned = new();

    void Awake() => m_Manager = GetComponent<ARTrackedImageManager>();

    void OnEnable()  => m_Manager.trackablesChanged.AddListener(OnChanged);
    void OnDisable() => m_Manager.trackablesChanged.RemoveListener(OnChanged);

    void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        // First detection of a marker: spawn its content.
        foreach (var image in args.added)
        {
            var go = Instantiate(m_ContentPrefab, image.transform.position, image.transform.rotation);
            m_Spawned[image.trackableId] = go;
        }

        // Each subsequent frame: follow the marker, but only while tracking is solid.
        foreach (var image in args.updated)
        {
            if (!m_Spawned.TryGetValue(image.trackableId, out var go))
                continue;

            bool tracking = image.trackingState == TrackingState.Tracking;
            go.SetActive(tracking); // hide instead of letting it float when the marker is lost
            if (tracking)
                go.transform.SetPositionAndRotation(image.transform.position, image.transform.rotation);
        }

        // Marker removed: destroy the content. `removed` is KeyValuePair<TrackableId, ARTrackedImage>.
        foreach (var removed in args.removed)
        {
            if (m_Spawned.Remove(removed.Key, out var go))
                Destroy(go);
        }
    }
}
