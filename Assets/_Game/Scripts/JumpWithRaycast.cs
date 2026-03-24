using UnityEngine;

public class JumpWithRaycast : MonoBehaviour
{
    public float jumpForce = 5f; // Lực nhảy
    public float jumpAngle = 45f; // Góc nhảy (0-90 độ)
    public float rayDistance = 0.1f; // Khoảng cách bắn tia
    public LayerMask groundLayer; // Layer của ground
    public Vector2 rayOffset = new Vector2(0, -0.5f); // Vị trí bắn tia so với center
    
    [Header("Trajectory Settings")]
    public int trajectoryPoints = 30; // Số điểm vẽ quỹ đạo
    public float trajectoryTimeStep = 0.1f; // Khoảng thời gian giữa các điểm
    public bool showTrajectory = true; // Bật/tắt hiển thị quỹ đạo
    
    private Rigidbody2D rb;

    void Start()
    {
        // Lấy component Rigidbody2D
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Kiểm tra có chạm đất không
        bool isGrounded = CheckGrounded();
        
        // Nhấn Space để nhảy
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }
    }

    void Jump()
    {
        // Tính vector vận tốc từ góc và lực
        float angleInRadians = jumpAngle * Mathf.Deg2Rad;
        Vector2 jumpVelocity = new Vector2(
            Mathf.Cos(angleInRadians) * jumpForce,
            Mathf.Sin(angleInRadians) * jumpForce
        );
        
        rb.linearVelocity = jumpVelocity;
    }

    bool CheckGrounded()
    {
        // Bắn tia từ vị trí nhân vật xuống dưới
        Vector2 rayOrigin = (Vector2)transform.position + rayOffset;
        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.down, rayDistance, groundLayer);
        
        return hit.collider != null;
    }

    void OnDrawGizmos()
    {
        // Vẽ tia check ground
        Vector2 rayOrigin = (Vector2)transform.position + rayOffset;
        
        if (CheckGrounded())
            Gizmos.color = Color.green;
        else
            Gizmos.color = Color.red;
            
        Gizmos.DrawLine(rayOrigin, rayOrigin + Vector2.down * rayDistance);
        Gizmos.DrawWireSphere(rayOrigin, 0.05f);
        
        // Vẽ quỹ đạo nhảy
        if (showTrajectory && CheckGrounded())
        {
            DrawTrajectory();
        }
    }

    void DrawTrajectory()
    {
        // Tính vector vận tốc ban đầu
        float angleInRadians = jumpAngle * Mathf.Deg2Rad;
        Vector2 velocity = new Vector2(
            Mathf.Cos(angleInRadians) * jumpForce,
            Mathf.Sin(angleInRadians) * jumpForce
        );
        
        Vector2 startPos = transform.position;
        Vector2 previousPoint = startPos;
        
        // Vẽ đường cong parabol
        Gizmos.color = Color.yellow;
        
        for (int i = 1; i <= trajectoryPoints; i++)
        {
            float time = i * trajectoryTimeStep;
            
            // Công thức chuyển động parabol: s = v0*t + 0.5*a*t^2
            Vector2 point = startPos + velocity * time + 0.5f * Physics2D.gravity * time * time;
            
            // Vẽ line giữa 2 điểm
            Gizmos.DrawLine(previousPoint, point);
            
            // Vẽ điểm nhỏ
            Gizmos.DrawWireSphere(point, 0.05f);
            
            previousPoint = point;
            
            // Dừng vẽ nếu chạm ground
            RaycastHit2D hit = Physics2D.Raycast(point, Vector2.down, 0.1f, groundLayer);
            if (hit.collider != null)
                break;
        }
        
        // Vẽ hướng nhảy ban đầu
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(startPos, startPos + velocity.normalized * 0.5f);
    }
}
