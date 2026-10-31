using UnityEngine;
using UnityEngine.InputSystem;

public class Spin : MonoBehaviour
{
    private AudioSource audioSource;
    [SerializeField] private ParticleSystem ps;

    private float rotationSpeed;
    private bool isSpinning = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        Application.targetFrameRate = 60;
    }

    void Update()
    {
        if (Pointer.current.press.wasPressedThisFrame)
        {
            rotationSpeed = Random.Range(800.0f, 1200.0f);
            isSpinning = true;

            ps.Play(); // 播放粒子效果
        }

        if (isSpinning)
        {
            transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
            rotationSpeed *= 0.995f;

            if (rotationSpeed <= 200f) ps.Stop(true, ParticleSystemStopBehavior.StopEmitting); // 停止粒子效果

            if (rotationSpeed <= 1f)
            {
                isSpinning = false;

                rotationSpeed = Random.Range(800.0f, 1200.0f); // Reset speed for next spin
            }
            else
            {
                // 每轉 45 度 (誤差小於一個影格的旋轉角度)，播放一次音效
                if (Mathf.Abs(transform.rotation.eulerAngles.z % 45) < rotationSpeed * Time.deltaTime)
                {
                    audioSource.PlayOneShot(audioSource.clip); // 播放音效
                }
            }
        }
    }
}
