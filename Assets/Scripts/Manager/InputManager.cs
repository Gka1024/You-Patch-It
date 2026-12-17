using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    public event System.Action OnEscapePressed;
    public event System.Action OnWindowPressed;

    void Start()
    {

    }

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            OnEscapePressed?.Invoke();


        if (Input.GetKeyDown(KeyCode.LeftWindows))
            OnWindowPressed?.Invoke();

    }
}
