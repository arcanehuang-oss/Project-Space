using System;
using UnityEngine;
using UnityEngine.UIElements;

public class DistanceUIController : MonoBehaviour
{
    private Label title;
    public GameObject car, flag;

    void Start()
    {
        title = GetComponent<UIDocument>().rootVisualElement.Q<Label>("title");
    }

    void Update()
    {
        title.text = $"離目標還有 {Math.Abs(car.transform.position.x - flag.transform.position.x):F2} m";
    }
}
