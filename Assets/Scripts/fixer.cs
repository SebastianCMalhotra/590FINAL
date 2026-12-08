using System;
using System.Collections.Generic;
using UnityEngine;

// Fingers: world-space offset captured at Start (unchanged).
// Thumb: optional parent-relative mode, so it still bends sensibly when your thumb
// bone chain doesn't match the source's (extra/missing bones, different rest angle).
[DefaultExecutionOrder(10000)]
public class CopyHandPoseByName : MonoBehaviour
{
    public Transform sourceRoot;
    public Transform targetRoot;

    [Header("Wrist Alignment")]
    public Vector3 wristRotationOffset = new Vector3(0f, 180f, 0f);

    [Header("Thumb")]
    [Tooltip("Bones whose name contains this text use the thumb settings (case-insensitive).")]
    public string thumbKeyword = "Thumb";

    [Tooltip("ON: thumb bones apply their rotation relative to YOUR thumb's own parent bones. " +
             "OFF: same world-space method as the fingers.")]
    public bool thumbUsesLocalDelta = true;

    [Tooltip("1 = full movement, lower = dampen thumb movement toward its rest pose. " +
             "Only applies when thumbUsesLocalDelta is ON.")]
    [Range(0f, 1f)] public float thumbStrength = 1f;

    private class BonePair
    {
        public Transform source;
        public Transform target;
        public Quaternion offset;          // source world -> target world at capture
        public Quaternion sourceBindLocal; // source localRotation at capture
        public Quaternion targetBindLocal; // target localRotation at capture
        public bool isWrist;
        public bool isThumb;
    }

    private readonly List<BonePair> _pairs = new();

    private void Start() => Capture();

    // Right-click the component header > Recapture (play mode, source hand open/rest).
    [ContextMenu("Recapture")]
    public void Capture()
    {
        if (sourceRoot == null) sourceRoot = transform;
        if (targetRoot == null) targetRoot = transform;

        AlignRoot(); // before capturing so both rigs share a world frame

        _pairs.Clear();

        var sourceByName = new Dictionary<string, Transform>();
        var sourceThumbs = new List<string>();
        foreach (var t in sourceRoot.GetComponentsInChildren<Transform>(true))
        {
            sourceByName.TryAdd(t.name, t);
            if (IsThumb(t.name)) sourceThumbs.Add(t.name);
        }

        var unmatched = new List<string>();
        var matchedThumbs = new List<string>();
        var unmatchedThumbs = new List<string>();

        foreach (var targetBone in targetRoot.GetComponentsInChildren<Transform>(true))
        {
            bool thumb = IsThumb(targetBone.name);

            if (!sourceByName.TryGetValue(targetBone.name, out var sourceBone))
            {
                unmatched.Add(targetBone.name);
                if (thumb) unmatchedThumbs.Add(targetBone.name);
                continue;
            }

            if (thumb) matchedThumbs.Add(targetBone.name);

            _pairs.Add(new BonePair
            {
                source = sourceBone,
                target = targetBone,
                offset = Quaternion.Inverse(sourceBone.rotation) * targetBone.rotation,
                sourceBindLocal = sourceBone.localRotation,
                targetBindLocal = targetBone.localRotation,
                isWrist = targetBone.name.Contains("Wrist"),
                isThumb = thumb
            });
        }

        Debug.Log($"[CopyHandPoseByName] matched {_pairs.Count} bones, " +
                  $"unmatched: {string.Join(", ", unmatched)}", this);
        Debug.Log($"[CopyHandPoseByName] THUMB source bones: {string.Join(", ", sourceThumbs)} | " +
                  $"target matched: {string.Join(", ", matchedThumbs)} | " +
                  $"target UNMATCHED: {string.Join(", ", unmatchedThumbs)}", this);
    }

    private bool IsThumb(string boneName) =>
        !string.IsNullOrEmpty(thumbKeyword) &&
        boneName.IndexOf(thumbKeyword, StringComparison.OrdinalIgnoreCase) >= 0;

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

        // pairs are stored parent-first, so parents are posed before children
        foreach (var p in _pairs)
        {
            if (p.source == null || p.target == null || p.isWrist) continue;

            if (p.isThumb && thumbUsesLocalDelta)
            {
                // rotation the source bone has made since rest, in its own local axes
                Quaternion dSrc = Quaternion.Inverse(p.sourceBindLocal) * p.source.localRotation;
                // re-express that rotation in the target bone's local axes
                Quaternion dTgt = Quaternion.Inverse(p.offset) * dSrc * p.offset;
                Quaternion result = p.targetBindLocal * dTgt;
                p.target.localRotation = Quaternion.Slerp(p.targetBindLocal, result, thumbStrength);
            }
            else
            {
                p.target.rotation = p.source.rotation * p.offset;
            }
        }
    }
}