using UnityEngine;

public class Bullet2D : MonoBehaviour
{
    public AudioClip hitSound;
    [Range(0f, 1f)] public float hitVolume = 1f;
    public float lifeTime = 3f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Enemy2D enemy = collision.gameObject.GetComponent<Enemy2D>();
        if (enemy != null)
        {
            enemy.Die();
        }
        else if (hitSound != null)
        {
            float vfxVol = PlayerPrefs.GetInt("VFX_On", 1) == 1 ? PlayerPrefs.GetFloat("VFX_Vol", 1f) : 0f;
            AudioSource.PlayClipAtPoint(hitSound, transform.position, hitVolume * vfxVol);
        }

        Destroy(gameObject);
    }
}
