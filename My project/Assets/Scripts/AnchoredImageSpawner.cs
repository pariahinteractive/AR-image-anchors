using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// p2-02-lock: anchor once, from a solid pose only.
// Guards with a HashSet so each marker is anchored exactly once.
// Also checks updated events — a marker may be added with a poor first pose
// and only reach solid Tracking a frame or two later.
//
// AF 6.0.6: TryAddAnchorAsync(Pose) returns Awaitable<Result<ARAnchor>>.
// Check result.status.IsSuccess(), then use result.value.
[RequireComponent(typeof(ARTrackedImageManager))]
public class AnchoredImageSpawner : MonoBehaviour
{
    [SerializeField] GameObject m_ContentPrefab;
    [SerializeField] ARAnchorManager m_AnchorManager;

    ARTrackedImageManager m_ImageManager;
    readonly HashSet<TrackableId> m_Anchored = new();

    void Awake() => m_ImageManager = GetComponent<ARTrackedImageManager>();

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

        // Reserve immediately — prevent concurrent calls from anchoring the same marker twice.
        m_Anchored.Add(image.trackableId);

        var pose = new Pose(image.transform.position, image.transform.rotation);
        var result = await m_AnchorManager.TryAddAnchorAsync(pose);

        if (!result.status.IsSuccess())
        {
            m_Anchored.Remove(image.trackableId); // allow retry on a later frame
            return;
        }

        var anchor = result.value;
        var content = Instantiate(m_ContentPrefab, anchor.transform.position, anchor.transform.rotation);
        content.transform.SetParent(anchor.transform, true);
    }
}
