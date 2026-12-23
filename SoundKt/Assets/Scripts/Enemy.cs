using UnityEngine;

public class Enemy2D : MonoBehaviour
{
    public float speed = 2.5f;
    public float attackRadius = 2.5f;
    public AudioClip deathSound;

    private Transform player;
    private bool isDead = false;
    private Collider2D col;
    private Rigidbody2D rb;

    void Start()
    {
        col = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    void Update()
    {
        if (isDead || player == null) return;

        transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, player.position) <= attackRadius)
        {
            GameManager2D.Instance.LoseLife();
            Destroy(gameObject);
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        if (deathSound != null)
        {
            float vfxVol = PlayerPrefs.GetInt("VFX_On", 1) == 1 ? PlayerPrefs.GetFloat("VFX_Vol", 1f) : 0f;
            AudioSource.PlayClipAtPoint(deathSound, transform.position, vfxVol);
        }

        GameManager2D.Instance.TriggerDistortion();

        if (col != null) col.enabled = false;
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 3f;
        }

        Destroy(gameObject, 2f);
    }
}
