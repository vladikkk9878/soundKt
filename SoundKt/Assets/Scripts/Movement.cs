using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private Rigidbody2D _rb;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }


    void Update()
    {
        float move = Input.GetAxis("Horizontal");
        _rb.linearVelocity = new Vector2(move * speed, _rb.linearVelocity.y);
    }
}
