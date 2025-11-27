using UnityEngine;

public class InteractionUI : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 1.5f, 0);

    void Update()
    {
        if (target != null)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(target.position + offset);
            transform.position = screenPos;
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
