using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class SplashScreenSwitcher : MonoBehaviour
{
    private const float waitForSeconds = 2f;
    private static readonly WaitForSeconds _wait = new(waitForSeconds);

    void Start()
    {
        StartCoroutine(SwitchSplashScreen());
    }

    IEnumerator SwitchSplashScreen()
    {
        yield return _wait;
        
        GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>("SplashImage").style.opacity = 0;
    }
}
