using UnityEngine;

public class PersonSlotAutoPlacer : MonoBehaviour
{
    [Header("XR Camera (optional, sonst wird Camera.main genommen)")]
    public Camera xrCamera;

    [Header("Offsets relativ zur Kamera")]
    public float forwardDistance = 2f;
    public float horizontalOffset = 0f; // z.B. -1, 0, +1 für links/mitte/rechts

    void Start()
    {
        if (xrCamera == null)
            xrCamera = Camera.main;

        if (xrCamera == null)
        {
            Debug.LogError("PersonSlotAutoPlacer: Keine Camera gefunden.");
            return;
        }

        // Position = vor der Kamera + seitlicher Offset
        Vector3 pos =
            xrCamera.transform.position +
            xrCamera.transform.forward * forwardDistance +
            xrCamera.transform.right * horizontalOffset;

        transform.position = pos;

        // Optional: grob in Richtung Kamera schauen lassen
        transform.LookAt(new Vector3(
            xrCamera.transform.position.x,
            transform.position.y,
            xrCamera.transform.position.z
        ));
    }
}
