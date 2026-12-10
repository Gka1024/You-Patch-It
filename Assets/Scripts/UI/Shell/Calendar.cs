using System;
using TMPro;
using UnityEngine;

public class Calendar : MonoBehaviour
{
    [SerializeField] private TMP_Text clockText;

    void Start()
    {
        Update();
    }

    private void Update()
    {
        if (Time.frameCount % 60 == 0)
            clockText.text = DateTime.Now.ToString("HH:mm");
    }
}