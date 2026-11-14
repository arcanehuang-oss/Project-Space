using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
[RequireComponent(typeof(UIDocument))]

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    private InputSystem_Actions inputActions;
    private List<GameObject> spawnedMeteorites;
    private VisualElement root, fadePanel;

    private Rigidbody rb;
    private AudioSource audioSource;

    [SerializeField] private List<AudioClip> audioClips;

    private bool isRespawning;

    void Awake()
    {
        // 初始化外部資源
        inputActions = new();

        // 初始化 UI Toolkit 元素
        root = GetComponent<UIDocument>().rootVisualElement;
        fadePanel = root.Q<VisualElement>("fadePanel");

        // 初始化內部組件
        rb = GetComponent<Rigidbody>();

        isRespawning = false;

        fadePanel.RegisterCallback<TransitionEndEvent>(OnTransitionEnd);
    }

    void Start()
    {
        spawnedMeteorites = MeteoriteSpawner.Instance.SpawnedMeteorites;

        // 播放飛行時音效
        audioSource = AudioSystem.AudioSource;
        audioSource.volume = 0.5f;
        AudioSystem.Play();
    }

    void OnEnable()
    {
        inputActions.Enable();
    }

    void OnDisable()
    {
        inputActions.Disable();
    }

    private void OnTransitionEnd(TransitionEndEvent evt)
    {
        /* 過渡結束時自動觸發 */

        // 只在淡出結束，opacity 為 1 時呼叫 meteoriteSpawner.RespawnMeteorites() 方法初始化遊戲場景
        if (fadePanel.style.opacity == 1)
        {
            transform.position = new(0, 0, 0);
            MeteoriteSpawner.Instance.RespawnMeteorites();
            FadeIn();
        }
        // 淡入結束，opacity 為 0 時呼叫 OnEnable() 方法重新啟用玩家控制
        else if (fadePanel.style.opacity == 0)
        {
            isRespawning = false;
            OnEnable();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        AudioSystem.PlayOneShot(audioClips[1]);
        rb.linearVelocity = Vector3.zero;
        FadeOut();
        isRespawning = true;

        // 禁用玩家控制，避免在淡出期間玩家仍然可以移動
        OnDisable();
    }

    void FadeIn() => fadePanel.style.opacity = 0;

    void FadeOut() => fadePanel.style.opacity = 1;

    void OnMove()
    {
        Vector2 moveInput = inputActions.Player.Move.ReadValue<Vector2>();
        Vector3 move = new(moveInput.x, 0, moveInput.y + 0.5f);

        rb.linearVelocity = move * 5f;
    }

    void FixedUpdate()
    {
        if (!isRespawning)
        {
            OnMove();

            for (int i = 0; i < spawnedMeteorites.Count; ++i)
            {
                // 如果玩家順利通過隕石，則播放歡呼音效（開始播放歡呼音效時，直到播放結束前不再繼續播放歡呼音效）
                if (Vector3.Distance(transform.position, spawnedMeteorites[i].transform.position) < 3f && spawnedMeteorites[i].transform.position.z < transform.position.z - 0.5f)
                {
                    AudioSystem.PlayOneInstance(audioClips[2], 0.2f);
                }
            }
        }
    }
}
