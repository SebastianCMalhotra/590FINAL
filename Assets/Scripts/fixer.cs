using System.Collections.Generic;
using UnityEngine;
 
// Same setup as before: assign sourceRoot + targetRoot, keep your wristRotationOffset.
// No baking step. Fix for converging fingers: instead of copying local-rotation deltas
// (which assumes both rigs share the same local bone axes), each bone's offset is
// captured in WORLD space at Start, after the root has been aligned.
[DefaultExecutionOrder(10000)]
public class CopyHandPoseByName : MonoBehaviour
{
    public Transform sourceRoot;
    public Transform targetRoot;
 
    [Header("Wrist Alignment")]
    public Vector3 wristRotationOffset = new Vector3(0f, 180f, 0f);
 
    private class BonePair
    {
        public Transform source;
        public Transform target;
        public Quaternion offset; // source world -> target world, captured at rest
        public bool isWrist;
    }
 
    private readonly List<BonePair> _pairs = new();
 
    private void Start() => Capture();
 
    // Right-click the component header > Recapture (while in play mode, with the
    // source hand in its open/rest pose) if the fingers ever look off.
    [ContextMenu("Recapture")]
    public void Capture()
    {
        if (sourceRoot == null) sourceRoot = transform;
        if (targetRoot == null) targetRoot = transform;
 
        AlignRoot(); // must happen BEFORE capturing so both rigs share a world frame
 
        _pairs.Clear();
 
        var sourceByName = new Dictionary<string, Transform>();
        foreach (var t in sourceRoot.GetComponentsInChildren<Transform>(true))
            sourceByName.TryAdd(t.name, t);
 
        var unmatched = new List<string>();
        foreach (var targetBone in targetRoot.GetComponentsInChildren<Transform>(true))
        {
            if (!sourceByName.TryGetValue(targetBone.name, out var sourceBone))
            {
                unmatched.Add(targetBone.name);
                continue;
            }
 
            _pairs.Add(new BonePair
            {
                source = sourceBone,
                target = targetBone,
                offset = Quaternion.Inverse(sourceBone.rotation) * targetBone.rotation,
                isWrist = targetBone.name.Contains("Wrist")
            });
        }
 
        Debug.Log($"[CopyHandPoseByName] matched {_pairs.Count} bones, " +
                  $"unmatched: {string.Join(", ", unmatched)}", this);
    }
 
    private void AlignRoot()
    {
        targetRoot.SetPositionAndRotation(
            sourceRoot.position,
            sourceRoot.rotation * Quaternion.Euler(wristRotationOffset));
    }
 
    private void LateUpdate()
    {
        if (sourceRoot == null || targetRoot == null) return;
 
        AlignRoot();
 
        foreach (var p in _pairs)
        {
            if (p.source == null || p.target == null || p.isWrist) continue;
            p.target.rotation = p.source.rotation * p.offset;
        }
    }
}
 