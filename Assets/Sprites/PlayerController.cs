using UnityEngine;
using UnityEngine.SceneManagement; // 切換場景必須引入

public class PlayerController : MonoBehaviour
{
    [Header("移動與跳躍數值")]
    public float jumpForce = 14.0f;    // 使用 Impulse 模式的建議跳躍力道
    public float walkForce = 30.0f;    // 左右移動施力
    public float maxWalkSpeed = 3.0f;  // 左右最大移動速度

    private Rigidbody2D rb;
    private Animator animator;
    private int key = 0;               // 記錄方向：右=1、左=-1、沒按=0

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // 1. Space 鍵跳躍（使用 AddForce，並限制垂直速度接近 0 才可跳，避免無限連跳）
        // ※ Unity 6 請使用 linearVelocity；若你是 Unity 2022 或更舊版本，請把 linearVelocity 改回 velocity
        if (Input.GetKeyDown(KeyCode.Space) && Mathf.Abs(rb.linearVelocity.y) < 0.01f)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        // 2. 偵測左右方向鍵（同時支援 A / D 鍵，方便測試）
        key = 0;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            key = 1;
        }
        else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            key = -1;
        }

        // 3. 角色依左右方向翻轉（localScale.x = ±1）
        if (key != 0)
        {
            transform.localScale = new Vector3(key, 1f, 1f);
        }

        // 4. 依角色移動速度控制走路動畫播放速度（停下時暫停，移動時播放）
        float speedx = Mathf.Abs(rb.linearVelocity.x);
        if (animator != null)
        {
            animator.speed = speedx / 2.0f;
        }

        // 5. 【防呆】如果玩家不小心掉出畫面最底部，重新載入遊戲場景
        if (transform.position.y < -10.0f)
        {
            SceneManager.LoadScene("GameScene");
        }
    }

    // 物理施力放在 FixedUpdate 中，不同電腦幀數下移動速度會更穩定
    void FixedUpdate()
    {
        float speedx = Mathf.Abs(rb.linearVelocity.x);
        if (speedx < maxWalkSpeed && key != 0)
        {
            rb.AddForce(Vector2.right * key * walkForce);
        }
    }

    // 6. 碰到設為 Trigger 且 Tag 為 Flag 的終點旗 → 切換至 ClearScene
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Flag"))
        {
            Debug.Log("抵達終點！切換到 ClearScene");
            SceneManager.LoadScene("ClearScene");
        }
    }
}