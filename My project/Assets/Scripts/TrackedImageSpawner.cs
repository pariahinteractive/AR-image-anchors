using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// p1-04-tracking-state: spawns content on detect, follows while tracking is solid,
// hides when tracking is lost, and destroys on remove.
// AF 6.0.6: `removed` is KeyValuePair<TrackableId, ARTrackedImage> — use .Key.
[RequireComponent(typeof(ARTrackedImageManager))]
public class TrackedImageSpawner : MonoBehaviour
{
    [SerializeField] GameObject m_ContentPrefab;

    ARTrackedImageManager m_Manager;
    readonly Dictionary<TrackableId, GameObject> m_Spawned = new();

    void Awake() => m_Manager = GetComponent<ARTrackedImageManager>();

    void OnEnable()  => m_Manager.trackablesChanged.AddListener(OnChanged);
    void OnDisable() => m_Manager.trackablesChanged.RemoveListener(OnChanged);

    void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (var image in args.added)
        {
            var go = Instantiate(m_ContentPrefab, image.transform.position, image.transform.rotation);
            m_Spawned[image.trackableId] = go;
        }

        foreach (var image in args.updated)
        {
            if (!m_Spawned.TryGetValue(image.trackableId, out var go))
                continue;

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
