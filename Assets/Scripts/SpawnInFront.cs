using System.Collections;
using UnityEngine;

public class SpawnInFront : MonoBehaviour
{
    [Header("References")]
    public OVRCameraRig ovrCameraRig;
    public GameObject prefabToSpawn;

    [Header("Spawn Settings")]
    public float distanceMeters = 3.0f;
    public bool keepOnSameHeightAsHead = true;   // true = auf Head-Höhe; false = auf Bodenhöhe (optional)
    public bool faceUserYawOnly = true;          // dreht das Objekt zum User (nur Yaw)

    private IEnumerator Start()
    {
        // Warten bis Tracking/Anchors wirklich verfügbar sind (1-2 Frames reicht oft, aber lieber robust)
        while (ovrCameraRig == null || ovrCameraRig.centerEyeAnchor == null)
            yield return null;

        Transform head = ovrCameraRig.centerEyeAnchor;

        // Forward flach machen (damit es "vor dir" auf der Horizontalen spawnt, nicht schräg nach oben/unten)
        Vector3 forward = head.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 spawnPos = head.position + forward * distanceMeters;

        if (keepOnSameHeightAsHead)
        {
            // ok so lassen
        }
        else
        {
            // optional: auf Bodenhöhe setzen (wenn du eine definierte Boden-Y hast)
            // spawnPos.y = 0f; // oder aus deinem "Floor" / Scene API etc.
        }

        Quaternion spawnRot = prefabToSpawn.transform.rotation;
        if (faceUserYawOnly)
        {
            // Objekt schaut den User an (nur um Y-Achse)
            Vector3 toUser = head.position - spawnPos;
            toUser.y = 0f;
            if (toUser.sqrMagnitude > 0.0001f)
                spawnRot = Quaternion.LookRotation(toUser.normalized, Vector3.up);
        }

        // NICHT parenten -> bleibt an der Stelle im World Space stehen
        Instantiate(prefabToSpawn, spawnPos, spawnRot);
    }
}
