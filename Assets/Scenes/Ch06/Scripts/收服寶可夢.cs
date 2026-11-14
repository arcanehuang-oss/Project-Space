using UnityEngine;
using UnityEngine.InputSystem;

public class PokeCapture : MonoBehaviour
{
    private static readonly int CaptureHash = Animator.StringToHash("Capture");
    private Animator animator;
    [SerializeField] private GameObject pokeBall;

    void Awake()
    {
        animator = GetComponent<Animator>();
        pokeBall.SetActive(false);
    }

    void OnThrow()
    {
        /* 已在丟球動畫中註冊為動畫事件 */
        if (pokeBall == null) return;

        pokeBall.SetActive(true);
        pokeBall.GetComponent<Rigidbody>().AddForce(Vector3.forward * 15f, ForceMode.Impulse);
    }

    void Update()
    {
        // 檢測到點擊螢幕就觸發丟球動畫，動畫結束後自動回到待機動畫。
        if (Pointer.current.press.wasPressedThisFrame)
        {
            animator.SetTrigger(CaptureHash);
        }
    }
}
