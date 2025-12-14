using UnityEngine;

// Attach this to your staff object. It wires the staff's FirePoint to the Gun automatically.
public class Staff : MonoBehaviour
{
    [Header("Where spells originate from (tip of the staff)")]
    public Transform firePoint;

    [Tooltip("Gun component that shoots spells. If left empty, will be auto-found in parent/children.")]
    public Gun gun;

    private void Reset()
    {
        // Try to auto-create a FirePoint child for convenience when adding the script
        if (firePoint == null)
        {
            var fp = new GameObject("FirePoint").transform;
            fp.SetParent(transform, false);
            fp.localPosition = new Vector3(0f, 0f, 0.5f); // slightly in front of the staff
            fp.localRotation = Quaternion.identity;        // Z+ points forward
            firePoint = fp;
        }
    }

    private void Awake()
    {
        if (gun == null)
        {
            gun = GetComponentInChildren<Gun>();
            if (gun == null) gun = GetComponentInParent<Gun>();
        }

        if (gun != null && firePoint != null)
        {
            gun.firePoint = firePoint;
        }
    }

    private void OnValidate()
    {
        // Keep Gun reference and FirePoint synced while editing
        if (gun == null)
        {
            gun = GetComponentInChildren<Gun>();
            if (gun == null) gun = GetComponentInParent<Gun>();
        }
        if (gun != null && firePoint != null)
        {
            gun.firePoint = firePoint;
        }
    }
}
