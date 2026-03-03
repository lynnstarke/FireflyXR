using UnityEngine;

public class PersonData : MonoBehaviour
{
    [Header("Person Info")]
    public string personName = "Person";
    public string description = "";
    
    [Header("References")]
    public Transform headTransform;
    
    [Header("Label Settings")]
    public Vector3 labelOffset = new Vector3(0, 0.3f, 0);
    
    private bool isBeingLookedAt = false;
    
    public bool IsBeingLookedAt
    {
        get => isBeingLookedAt;
        set
        {
            if (isBeingLookedAt != value)
            {
                isBeingLookedAt = value;
                OnLookStateChanged(isBeingLookedAt);
            }
        }
    }
    
    private void OnLookStateChanged(bool lookedAt)
    {
        if (lookedAt)
        {
            PersonLabelManager.Instance?.ShowLabel(this);
        }
        else
        {
            PersonLabelManager.Instance?.HideLabel(this);
        }
    }
    
    public Vector3 GetLabelWorldPosition()
    {
        Transform labelAnchor = headTransform != null ? headTransform : transform;
        return labelAnchor.position + labelOffset;
    }
}
