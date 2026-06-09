using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// p2-01-anchor: on first detection, create a world anchor at the marker pose
// and reparent content to it. The anchor is maintained by the device, so content
// stays put even when the marker leaves the camera.
//
// AF 6.0.6: TryAddAnchorAsync(Pose) returns Awaitable<Result<ARAnchor>>.
// Check result.status.IsSuccess(), then use result.value.
[RequireComponent(typeof(ARTrackedImageManager))]
public class AnchoredImageSpawner : MonoBehaviour
{
    [SerializeField] GameObject m_ContentPrefab;
    [SerializeField] ARAnchorManager m_AnchorManager;

    ARTrackedImageManager m_ImageManager;

    void Awake() => m_ImageManager = GetComponent<ARTrackedImageManager>();

    void OnEnable()  => m_ImageManager.trackablesChanged.AddListener(OnChanged);
    void OnDisable() => m_ImageManager.trackablesChanged.RemoveListener(OnChanged);

    void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (var image in args.added)
            TryAnchor(image);
    }

    async void TryAnchor(ARTrackedImage image)
    {
        var pose = new Pose(image.transform.position, image.transform.rotation);
        var result = await m_AnchorManager.TryAddAnchorAsync(pose);

        if (!result.status.IsSuccess())
            return;

        var anchor = result.value;
        var content = Instantiate(m_ContentPrefab, anchor.transform.position, anchor.transform.rotation);
        content.transform.SetParent(anchor.transform, true);
    }
}
