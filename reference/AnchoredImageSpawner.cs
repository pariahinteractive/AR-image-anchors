using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Part 2 end state (tags: p2-01-anchor + p2-02-lock).
// Instead of parenting content to the tracked image (which updates every frame
// and jitters), this anchors content the first time a marker is seen with a
// solid pose. The device keeps the anchor steady, so content stays put even
// when the marker flickers or leaves the camera entirely.
//
// AF 6.0.6 notes:
//  - ARAnchorManager.TryAddAnchorAsync(Pose) returns Awaitable<Result<ARAnchor>>.
//  - Check result.status.IsSuccess(), then use result.value.
//  - Unity recommends TryAddAnchorAsync over adding an ARAnchor component at runtime.
[RequireComponent(typeof(ARTrackedImageManager))]
public class AnchoredImageSpawner : MonoBehaviour
{
    [SerializeField] GameObject m_ContentPrefab;
    [SerializeField] ARAnchorManager m_AnchorManager;

    ARTrackedImageManager m_ImageManager;

    // Markers we've already anchored, so we never anchor the same one twice
    // and never re-snap it to a noisy later pose.
    readonly HashSet<TrackableId> m_Anchored = new();

    void Awake() => m_ImageManager = GetComponent<ARTrackedImageManager>();

    void OnEnable()  => m_ImageManager.trackablesChanged.AddListener(OnChanged);
    void OnDisable() => m_ImageManager.trackablesChanged.RemoveListener(OnChanged);

    void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (var image in args.added)
            TryAnchor(image);

        // Also check `updated`: a marker may be added with a poor first pose and
        // only reach a solid Tracking state a frame or two later.
        foreach (var image in args.updated)
            TryAnchor(image);
    }

    async void TryAnchor(ARTrackedImage image)
    {
        if (m_Anchored.Contains(image.trackableId)) return;     // already placed — leave it alone
        if (image.trackingState != TrackingState.Tracking) return; // wait for a solid pose

        // Reserve the id immediately so a flurry of updates can't fire this twice.
        m_Anchored.Add(image.trackableId);

        var pose = new Pose(image.transform.position, image.transform.rotation);
        var result = await m_AnchorManager.TryAddAnchorAsync(pose);

        if (!result.status.IsSuccess())
        {
            m_Anchored.Remove(image.trackableId); // failed — allow a retry on a later frame
            return;
        }

        var anchor = result.value;
        var content = Instantiate(m_ContentPrefab, anchor.transform.position, anchor.transform.rotation);
        content.transform.SetParent(anchor.transform, true); // worldPositionStays: true
        // Content now lives on the anchor, not the marker. It will not move again
        // when the image drops to Limited or leaves view — that's the stability win.
    }
}
