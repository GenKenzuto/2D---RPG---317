using UnityEngine;
using UnityEngine.InputSystem;

public class inputPlayer : MonoBehaviour
{
    [SerializeField] private InputAction moveAction;

    [SerializeField] private Rigidbody2D rb;

    [SerializeField] private Vector2 moveInput;

    [SerializeField] private int moveSpeed ;

    public static inputPlayer instance;

    void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject); 

        rb = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    private void Move()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        rb.linearVelocity = moveInput * moveSpeed;
    }
}
