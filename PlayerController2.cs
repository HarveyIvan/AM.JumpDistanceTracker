using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(CharacterController))]
public class PlayerController2 : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float runSpeed  = 10f;

    [Header("Jumping & Gravity")]
    public float jumpForce = 8f;     
    public float gravity   = -9.81f; 

    [Tooltip("Press Space slightly before landing and still jump.")]
    public float jumpBufferTime = 0.12f;

    [Tooltip("Allow a jump shortly after stepping off a ledge.")]
    public float coyoteTime = 0.10f;

    [Header("UI (assign one)")]
    public TMP_Text distanceTMP;
    public Text distanceUI;
    public Vector2 topRightPadding = new Vector2(20f, 20f);

    private CharacterController cc;
    private Vector3 velocity;           
    private Vector3 startPosition;

    
    private float lastGroundedTime = -999f;
    private float lastJumpPressedTime = -999f;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        startPosition = transform.position;

        AnchorTextTopRight(distanceTMP);
        AnchorTextTopRight(distanceUI);
    }

    void Update()
    {
        HandleMovement();
        HandleJumpBuffered();
        UpdateDistanceDisplay();
    }

    private void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        bool running = Input.GetKey(KeyCode.LeftShift);
        float speed  = running ? runSpeed : moveSpeed;

        Vector3 move = (transform.right * h + transform.forward * v).normalized * speed;
        cc.Move(new Vector3(move.x, 0f, move.z) * Time.deltaTime);
    }

    private void HandleJumpBuffered()
    {
        
        if (Input.GetKeyDown(KeyCode.Space))
            lastJumpPressedTime = Time.time;

        
        if (cc.isGrounded)
        {
            lastGroundedTime = Time.time;

            
            if (velocity.y < 0f)
                velocity.y = -2f;
        }

        
        bool canUseBufferedJump =
            (Time.time - lastJumpPressedTime <= jumpBufferTime) &&
            (Time.time - lastGroundedTime  <= coyoteTime);

        if (canUseBufferedJump)
        {
            velocity.y = jumpForce;
            
            lastJumpPressedTime = -999f;
            lastGroundedTime    = -999f;
        }

        
        velocity.y += gravity * Time.deltaTime;

       
        cc.Move(Vector3.up * velocity.y * Time.deltaTime);
    }

    private void UpdateDistanceDisplay()
    {
    
    Vector3 displacement = transform.position - startPosition;

    
    string formatted = $"Player moved to: ({displacement.x:F2}, {displacement.y:F2}, {displacement.z:F2})";

    
    if (distanceTMP != null)
        distanceTMP.text = formatted;

    if (distanceUI != null)
        distanceUI.text = formatted;

    
    Debug.Log(formatted);
    }


    
    private void AnchorTextTopRight(TMP_Text txt)
    {
        if (txt == null) return;
        var rt = txt.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-topRightPadding.x, -topRightPadding.y);
    }
    private void AnchorTextTopRight(Text txt)
    {
        if (txt == null) return;
        var rt = txt.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-topRightPadding.x, -topRightPadding.y);
    }
}

