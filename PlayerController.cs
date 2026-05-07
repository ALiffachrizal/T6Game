using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f;
    private Rigidbody2D rb;
    private Vector2 movement;
    private Animator anim;

    [Header("Pengaturan Serangan")]
    public Transform attackPoint;
    public float attackRange = 0.5f;
    public LayerMask enemyLayers;

    [Header("Pengaturan Audio")]
    public AudioClip suaraAyunan;
    private AudioSource audioSrc;

    [Header("Pengaturan Tanam")]
    public GameObject bibitPrefab;
    public AudioClip suaraTanam;


    public int maksimalBibit = 6;

    private bool mauMukul = false;
    private bool diAreaTanam = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        audioSrc = GetComponent<AudioSource>();
    }

    void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();
    }

    void OnAttack(InputValue value)
    {
        if (value.isPressed)
        {
            mauMukul = true;
        }
    }


    void OnInteract(InputValue value)
    {
        if (value.isPressed)
        {
            ProsesTanam();
        }
    }

    void Update()
    {
        anim.SetFloat("Horizontal", movement.x);
        anim.SetFloat("Vertical", movement.y);
        anim.SetFloat("Speed", movement.sqrMagnitude);

        if (mauMukul)
        {
            if (!EventSystem.current.IsPointerOverGameObject())
            {
                Serang();
            }
            mauMukul = false;
        }

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ProsesTanam();
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);
    }

    void Serang()
    {
        anim.SetTrigger("pukul");
        if (audioSrc != null && suaraAyunan != null) audioSrc.PlayOneShot(suaraAyunan);

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);
        foreach (Collider2D enemy in hitEnemies)
        {
            HamaFSM hama = enemy.GetComponent<HamaFSM>();
            if (hama != null) hama.AyamMati();
        }
    }

  
    void ProsesTanam()
    {
        // 1. apakah karakter berdiri di atas tanah coklat
        if (diAreaTanam)
        {
            GameObject[] bibitDiKebun = GameObject.FindGameObjectsWithTag("Bibit");

            if (bibitDiKebun.Length < maksimalBibit)
            {
                EksekusiTanamBibit();
            }
            else
            {
                Debug.Log("Kebun penuh! Tunggu dipanen atau dimakan ayam dulu.");
            }
        }
        else
        {
            Debug.Log("Gagal nanam! Harus berdiri di area tanah coklat.");
        }
    }

    void EksekusiTanamBibit()
    {
        if (bibitPrefab != null)
        {
            Instantiate(bibitPrefab, transform.position, Quaternion.identity);

            if (audioSrc != null && suaraTanam != null)
            {
                audioSrc.PlayOneShot(suaraTanam);
            }

            Debug.Log("Bibit berhasil ditanam!");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("ZonaTanam"))
        {
            diAreaTanam = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("ZonaTanam"))
        {
            diAreaTanam = false;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}