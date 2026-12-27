using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject player; // 拖入 Hierarchy 中的 cat

    void Start()
    {
        // 若忘記手動拖曳，也會自動尋找名稱為 cat 的物件
        if (player == null)
        {
            player = GameObject.Find("cat");
        }
    }

    void Update()
    {
        if (player == null) return;

        Vector3 playerPos = player.transform.position;

        // 直接同步 y 座標（不需平滑運動）；x 與 z 維持相機原本位置
        transform.position = new Vector3(
            transform.position.x,
            playerPos.y,
            transform.position.z
        );

        // （選用）若只想讓相機往上跟、掉下來時不跟著降，可把上面換成這行：
        // float newY = Mathf.Max(transform.position.y, playerPos.y);
        // transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}