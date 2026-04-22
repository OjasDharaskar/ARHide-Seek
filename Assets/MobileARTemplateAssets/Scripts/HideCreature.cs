using UnityEngine;

public class HideCreature : MonoBehaviour
{
    [Header("Look Settings")]
    public float hideDelay = 0.4f;
    public float lookThreshold = 0.97f; // strict focus
    public float minDistance = 0.3f;    // ignore if too close

    private float lookTimer = 0f;
    private bool isHidden = false;

    private Camera arCamera;
    private Renderer objectRenderer;
    private CreatureMove movementScript;

    void Start()
    {
        arCamera = Camera.main;
        objectRenderer = GetComponent<Renderer>();
        movementScript = GetComponent<CreatureMove>();
    }

    void Update()
    {
        if (isHidden || arCamera == null || movementScript == null) return;

        if (IsUserLooking())
        {
            lookTimer += Time.deltaTime;

            // Pause movement ONLY after slight focus
            if (lookTimer > 0.1f)
                movementScript.canMove = false;

            if (lookTimer >= hideDelay)
            {
                HideObject();
            }
        }
        else
        {
            lookTimer = 0f;
            movementScript.canMove = true;
        }
    }

    bool IsUserLooking()
    {
        Vector3 toObject = (transform.position - arCamera.transform.position).normalized;

        float dot = Vector3.Dot(arCamera.transform.forward, toObject);
        float distance = Vector3.Distance(arCamera.transform.position, transform.position);

        return dot > lookThreshold && distance > minDistance;
    }

    void HideObject()
    {
        isHidden = true;

        if (objectRenderer != null)
            objectRenderer.enabled = false;
    }
}