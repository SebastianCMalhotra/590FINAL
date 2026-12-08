using UnityEngine;

public class SnapTurnHandler : MonoBehaviour
{
    
    [Header("References")]
    [SerializeField] private Transform centerEyeAnchor;

    [Header("Turn Settings")]
    [SerializeField] private float snapAngle = 45f;
    [SerializeField] private float snapThreshold = 0.7f;
    [SerializeField] private float resetThreshold = 0.25f;
    [SerializeField] private float cooldown = 0.2f;
    [SerializeField] private bool useRightThumbstick = true;

    private bool canSnap = true;
    private float cooldownTimer;

    private void Awake()
    {
        if (centerEyeAnchor == null)
        {
            OVRCameraRig rig = GetComponent<OVRCameraRig>();
            if (rig != null)
            {
                centerEyeAnchor = rig.centerEyeAnchor;
            }
        }
    }

    private void Update()
    {
        if (!canSnap)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f)
            {
                canSnap = true;
            }
        }

        Vector2 stickInput = useRightThumbstick
            ? OVRInput.Get(OVRInput.Axis2D.SecondaryThumbstick)
            : OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick);

        if (canSnap && Mathf.Abs(stickInput.x) >= snapThreshold)
        {
            float direction = Mathf.Sign(stickInput.x);
            Snap(direction * snapAngle);
            canSnap = false;
            cooldownTimer = cooldown;
        }
        else if (!canSnap && cooldownTimer <= 0f && Mathf.Abs(stickInput.x) <= resetThreshold)
        {
            canSnap = true;
        }
    }

    private void Snap(float angleDegrees)
    {
        Vector3 pivot = centerEyeAnchor != null ? centerEyeAnchor.position : transform.position;
        transform.RotateAround(pivot, Vector3.up, angleDegrees);
    }
}
