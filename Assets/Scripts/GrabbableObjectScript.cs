using System;
using Meta.XR.MRUtilityKit.SceneDecorator;
using UnityEngine;

public class GrabbableObjectScript : MonoBehaviour
{
    
    private bool IsGrabbed = false;
    private bool IsPointedAt = false;

    public Color CanGrabColor = new Color(1f, 1f, 1f); // default is white
    public Color IsGrabbedColor = new Color(0f, 1f, 0f); // default is green

    // has to be a number higher than 1.0, but please god not higher than 1.1 or something like that
    [Range(1f, 1.1f)]
    public float OutlineThickness = 1.05f;
    [Range(0f, 1.5f)]
    public float ColorTransitionDuration = 0.5f;
    [Range(0f, 1.5f)]
    public float OutlineTransitionDuration = 0.5f;
    private float ElapsedColorTime = 0f;
    private float ElapsedOutlineTime = 0f;

    public void ObjectGrabbed() {IsGrabbed = true;}
    public void ObjectReleased() {IsGrabbed = false;}
    public void ObjectPointedAt() {IsPointedAt = true;}
    public void ObjectPointedOff() {IsPointedAt = false;}


    public MeshRenderer targetRenderer;
    public Material instanceMaterial;

    void Start()
    {
        // Fallback if not assigned in the Inspector
        if (targetRenderer == null)
        {
            targetRenderer = GetComponentInChildren<MeshRenderer>();
        }

        if (targetRenderer != null)
        {
            Material[] mats = targetRenderer.materials;
            instanceMaterial = mats[1];
            // NOTE TO SELF THIS MIGHT DESTORY EVERYTHING, REMEMBER THIS LINE.
        }
    }

    void Update()
    {
        if (instanceMaterial == null) {return;}
        UpdateColor();
        UpdateOutline();
    }

    private void UpdateColor()
    {
        ElapsedColorTime += Time.deltaTime * (IsGrabbed ? 1f:-1f);
        ElapsedColorTime = Mathf.Clamp(ElapsedColorTime, 0f, ColorTransitionDuration);
        float t = ElapsedColorTime / ColorTransitionDuration;
        t = Mathf.SmoothStep(0f, 1f, t);
        instanceMaterial.SetColor("_OutlineColor", Color.Lerp(CanGrabColor, IsGrabbedColor, t));
    }

    private void UpdateOutline()
    {
        ElapsedOutlineTime += Time.deltaTime * (IsPointedAt ? 1f:-1f);
        ElapsedOutlineTime = Mathf.Clamp(ElapsedOutlineTime, 0f, OutlineTransitionDuration);
        float t = ElapsedOutlineTime / OutlineTransitionDuration;
        t = Mathf.SmoothStep(0f, 1f, t);
        instanceMaterial.SetFloat("_OutlineSize", Mathf.Lerp(0.99f, OutlineThickness, t));
    }

}
