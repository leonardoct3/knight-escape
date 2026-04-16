using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D _rb;
    public float speed;
    private AudioSource _audioSource;
    private Vector2 _moveInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        _moveInput = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        var movement = new Vector2(_moveInput.x, _moveInput.y);
        if (movement.magnitude > 1f) movement.Normalize();
        
        _rb.MovePosition(_rb.position + movement * (speed * Time.fixedDeltaTime));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coletavel"))
        {
            if (_audioSource != null) _audioSource.Play();
            GameController.Collect();
            Destroy(other.gameObject);
        }
    }
}