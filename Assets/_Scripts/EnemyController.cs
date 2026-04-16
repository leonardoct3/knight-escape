using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public Vector2 moveDirection = Vector2.zero;

    public float speed = 2f;
    
    public AudioClip explosionSound;
    [Range(0f, 1f)] public float explosionVolume = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        
    }

    // Update is called once per frame
    private void Update()
    {
        if (speed > 0)
        {
            transform.Translate(moveDirection.normalized * (speed * Time.deltaTime), Space.World);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (explosionSound != null)
            {
                // Tocar o som na posição da câmera principal para não perder volume pelo 3D (Spatial Blend)
                AudioSource.PlayClipAtPoint(explosionSound, Camera.main.transform.position, explosionVolume);
            }
            GameController.HitEnemy();
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            if (explosionSound != null)
            {
                // Tocar o som na posição da câmera principal para não perder volume pelo 3D (Spatial Blend)
                AudioSource.PlayClipAtPoint(explosionSound, Camera.main.transform.position, explosionVolume);
            }
            GameController.HitEnemy();
            Destroy(gameObject);
        }
    }
}
