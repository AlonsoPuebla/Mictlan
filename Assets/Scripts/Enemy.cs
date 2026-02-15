using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int maxHealth = 3;

    private int currentHealth;
    private Renderer rend;
    private Color originalColor;
    public GameObject deathParticlesPrefab;
    public float moveSpeed = 3f;
    private Transform player;


    void Start()
    {
        currentHealth = maxHealth;

        player = GameObject.FindGameObjectWithTag("Player").transform;

        rend = GetComponent<Renderer>();
        originalColor = rend.material.color;
    }

    void Update()
    {
        if (player != null)
        {
            Vector3 direction = player.position - transform.position;

            direction.y = 1f; // 🔥 Ignora altura

            direction = direction.normalized;

            transform.position += direction * moveSpeed * Time.deltaTime;

            // 🔥 Fuerza que siempre esté pegado al piso
            transform.position = new Vector3(
                transform.position.x,
                1f,
                transform.position.z
            );
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;

        StartCoroutine(HitFlash());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        StartCoroutine(DeathSequence());
    }

    System.Collections.IEnumerator HitFlash()
    {
        rend.material.color = Color.red;

        yield return new WaitForSeconds(0.1f);

        rend.material.color = originalColor;
    }

    System.Collections.IEnumerator DeathSequence()
    {
        Vector3 originalScale = transform.localScale;
        Vector3 biggerScale = originalScale * 1.2f;

        // Pequeño freeze
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(0.04f);
        Time.timeScale = 1f;

        float t = 0f;

        // Escala hacia grande
        while (t < 1f)
        {
            t += Time.deltaTime * 15f;
            transform.localScale = Vector3.Lerp(originalScale, biggerScale, t);
            yield return null;
        }

        t = 0f;

        // Escala hacia pequeño
        while (t < 1f)
        {
            t += Time.deltaTime * 20f;
            transform.localScale = Vector3.Lerp(biggerScale, Vector3.zero, t);
            yield return null;
        }
        Instantiate(deathParticlesPrefab, transform.position, Quaternion.identity);
        if (GameManager.instance != null)
            GameManager.instance.AddKill();
        Destroy(gameObject);
    }
}

