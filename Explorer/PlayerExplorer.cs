using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class PlayerExplorer : MonoBehaviour
{
    public float walkSpeed = 4f;
    public float dashSpeed = 6f;
    public LayerMask collisionMask;

    public GameObject interactionUIPrefab; // Drag prefab [E] di Inspector
    public Canvas uiCanvas; // Drag Canvas dari Hierarchy

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movement;
    private bool isDashing;

    private InteractableObject nearbyObject;
    private GameObject currentUI;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (DialogUIManager.isInDialog) return;

        if (Input.GetKeyDown(KeyCode.E) && nearbyObject != null)
        {
            if (nearbyObject.CanInteract())
                nearbyObject.Interact();
        }

        // Input gerakan
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if (movement.sqrMagnitude > 1)
            movement = movement.normalized;

        // Cek Dash
        isDashing = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        // Update animasi
        if (movement != Vector2.zero)
        {
            animator.SetFloat("MoveX", movement.x);
            animator.SetFloat("MoveY", movement.y);
            animator.SetBool("Moving", true);
        }
        else
        {
            animator.SetBool("Moving", false);
        }
    }

    void FixedUpdate()
    {
        if (movement != Vector2.zero)
        {
            float currentSpeed = isDashing ? dashSpeed : walkSpeed;
            Vector2 moveDir = movement.normalized;
            Vector2 targetPos = rb.position + moveDir * currentSpeed * Time.fixedDeltaTime;

            if (!Physics2D.OverlapCircle(targetPos, 0.1f, collisionMask))
                rb.MovePosition(targetPos);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<InteractableObject>(out InteractableObject obj) && obj.CanInteract())
        {
            nearbyObject = obj;
            Debug.Log("🟢 Mendekati " + obj.name);

            if (interactionUIPrefab != null && uiCanvas != null)
            {
                currentUI = Instantiate(interactionUIPrefab, Vector3.zero, Quaternion.identity, uiCanvas.transform);

                InteractionUI uiScript = currentUI.GetComponent<InteractionUI>();
                if (uiScript != null)
                {
                    uiScript.SetTarget(obj.transform);
                }
                else
                {
                    Debug.LogWarning("⚠️ InteractionUI script tidak ditemukan di prefab!");
                }
            }
            else
            {
                Debug.LogWarning("⚠️ interactionUIPrefab atau uiCanvas belum disetel di Inspector.");
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent<InteractableObject>(out InteractableObject obj))
        {
            if (nearbyObject == obj)
            {
                nearbyObject = null;
                Debug.Log("🔴 Menjauh dari " + obj.name);

                if (currentUI != null)
                {
                    Destroy(currentUI);
                    currentUI = null;
                }
            }
        }
    }
}
