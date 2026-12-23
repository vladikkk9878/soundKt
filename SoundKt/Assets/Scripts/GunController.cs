using UnityEngine;

public class GunController : MonoBehaviour
{
    [Header("Движение и стрельба")]
    public float moveSpeed = 7f;
    public float screenLimitX = 8f;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 15f;

    [Header("Звук")]
    public AudioSource shootAudioSource;
    public AudioClip shootClip;

    private int facingDirection = 1;

    void Update()
    {
        if (Time.timeScale == 0f) return;

        float move = Input.GetAxisRaw("Horizontal");

        if (move > 0f)
        {
            facingDirection = 1;
            if (firePoint != null)
            {
                firePoint.localPosition = new Vector3(Mathf.Abs(firePoint.localPosition.x), firePoint.localPosition.y, 0f);
            }
        }
        else if (move < 0f)
        {
            facingDirection = -1;
            if (firePoint != null)
            {
                firePoint.localPosition = new Vector3(-Mathf.Abs(firePoint.localPosition.x), firePoint.localPosition.y, 0f);
            }
        }

        transform.position += Vector3.right * move * moveSpeed * Time.deltaTime;

        float clampedX = Mathf.Clamp(transform.position.x, -screenLimitX, screenLimitX);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);

        if (shootAudioSource != null)
        {
            shootAudioSource.panStereo = Mathf.Clamp(transform.position.x / screenLimitX, -1f, 1f);
        }

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        Collider2D gunCol = GetComponent<Collider2D>();
        Collider2D bulletCol = bullet.GetComponent<Collider2D>();
        if (gunCol != null && bulletCol != null)
        {
            Physics2D.IgnoreCollision(gunCol, bulletCol);
        }

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.right * facingDirection * bulletSpeed;
        }

        if (shootAudioSource != null && shootClip != null)
        {
            shootAudioSource.PlayOneShot(shootClip);
        }
    }
}
