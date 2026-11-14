using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PokeBallController : MonoBehaviour
{
    private Rigidbody _rigidbody;

    [Header("Pokemon")]
    [SerializeField] private Transform _capturedPokemon;

    [Header("Effects")]
    [SerializeField] private ParticleSystem _inhaleLight;
    [SerializeField] private ParticleSystem _capturedFlash;

    private Vector3 _capturePosition = new(90, 1, 55);
    private readonly float _captureTime = 0.8f;
    private bool _isCapturing;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();

        _isCapturing = false;
    }

    private void OnCollisionEnter(Collision other)
    {
        // 僅在確認碰撞到的是 Pokemon 時，開始捕捉流程
        if (!other.gameObject.CompareTag("Pokemon"))
            return;

        // 確保只收服一次
        if (_isCapturing)
            return;

        // 停止精靈球的物理運動，並開始發射收服光束
        _rigidbody.isKinematic = true;
        _isCapturing = true;

        _inhaleLight.Play();

        // 開始進行收服協程
        StartCoroutine(Capture());
    }

    private IEnumerator Capture()
    {
        // 每一幀都將精靈球移動到更靠近收服位置的地方
        while (Vector3.Distance(transform.position, _capturePosition) >= 0.1f)
        {
            transform.position = Vector3.Lerp(
                transform.position,
                _capturePosition,
                Time.deltaTime * 3f
            );

            yield return null;
        }

        transform.position = _capturePosition;

        Vector3 startPos = _capturedPokemon.position;
        Vector3 startScale = _capturedPokemon.localScale;
        float duration = 0.5f;
        float timer = 0f;

        // 在指定時間內，逐幀將寶可夢移向精靈球並縮小至零。
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration; // 計算動畫進度，範圍約為 0 到 1。

            _capturedPokemon.position = Vector3.Lerp(startPos, transform.position, t);
            _capturedPokemon.localScale = Vector3.Lerp(startScale, Vector3.zero, t);

            yield return null; // 等待下一幀，讓動畫平順播放。
        }

        _inhaleLight.Stop(true, ParticleSystemStopBehavior.StopEmitting);

        _rigidbody.isKinematic = false;
        _rigidbody.linearVelocity = Vector3.zero;

        // 經過一段時間後，播放收服成功的閃光效果，並隱藏寶可夢模型。
        yield return new WaitForSeconds(_captureTime);
        _capturedFlash.Play();
        _capturedPokemon.gameObject.SetActive(false);

        print("Pokemon Captured!");

        WaitForSeconds _waitFor1Seconds = new(1f);
        yield return _waitFor1Seconds;

        // 在收服完成後，將精靈球物件銷毀。
        Destroy(gameObject);
    }
}