using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerController : MonoBehaviour
{
    private float h, v;

    [Header("設定")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator ac;
    [SerializeField] private CircleCollider2D cc;
    [SerializeField] private float playerRadius;
    [SerializeField] private Vector3 minBounds, maxBounds;

    [Header("体力")]
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private int initialHealth = 30;
    private int health;
    private SpriteRenderer sr;
    private Color originalColor;
    private Color flashColor = new Color(1f, 0.5f, 0.5f, 0.4f);
    private bool isInvincible;

    [Header("武器")]
    [SerializeField] private int weaponLevel;
    [SerializeField]
    private WeaponGroup[] weapons;

    [Header("ミサイル")]
    [SerializeField] private int missileCount;
    [SerializeField] private GameObject pMissile;
    [SerializeField] private Weapon[] missiles;

    [Header("弾")]
    [SerializeField] private GameObject pBullet;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private Transform bulletParent;


    void Start()
    {
        InitializeData();
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
        health = initialHealth;
        //InitializeWeapon();
    }

    //private void InitializeWeapon()
    //{
    //    weapons = new List<Weapon>()
    //    {
    //        new Weapon() { offset = new Vector2(0, 0.5f), angle = 15f },
    //        new Weapon() { offset = new Vector2(0, 0.5f), angle = 0f },
    //        new Weapon() { offset = new Vector2(0, 0.5f), angle = -15f },
    //    };
    //}

    private void InitializeData()
    {
        playerRadius = cc.radius;
        minBounds = Camera.main.ViewportToWorldPoint(Vector3.zero);
        maxBounds = Camera.main.ViewportToWorldPoint(Vector3.one);
    }

    // Update is called once per frame
    void Update()
    {
        // 入力をとってくる
        HandleInput();
        HandleFire();

        // アニメーション更新
        UpdateAnimator();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Power"))
        {
            weaponLevel = Mathf.Clamp(weaponLevel + 1, 0, weapons.Length - 1);
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("MissileUp"))
        {
            missileCount++;
            Destroy(collision.gameObject);
        }
    }
 
    private void HandleFire()
    {
        if (Input.GetButtonDown("F1"))
        {
            foreach (var weapon in weapons[weaponLevel].weapons)
            {
                weapon.Fire(pBullet, transform.position,
                    bulletSpeed,bulletParent);
            }
        }

        if (missileCount > 0 && pMissile != null && Input.GetButtonDown("Fire3"))
        {
            foreach (var missile in missiles)
            {
                missile.Fire(pMissile, transform.position, 0f, bulletParent);
            }
            missileCount--;
        }
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }


    private void HandleInput()
    {
        h = Input.GetAxisRaw("H");
        v = Input.GetAxisRaw("V");
    }
    private void UpdateAnimator()
    {
        ac.SetFloat("hori", h);
    }
    private void MovePlayer()
    {
        Vector2 nv = new Vector2(h, v) * moveSpeed;
                
        nv = ClampWithinBounds(nv);

        //PassBounds(nv);

        rb.linearVelocity = nv;
    }

    private void PassBounds(Vector2 nv)
    {
        Vector2 np = transform.position;
        //左の制限
        if ((transform.position.x < minBounds.x) && nv.x < 0)
            np.x = maxBounds.x + playerRadius;
        //右の制限
        else if ((transform.position.x > maxBounds.x) && nv.x > 0)
            np.x = minBounds.x - playerRadius;

        transform.position = np;
    }


    private Vector2 ClampWithinBounds(Vector2 nv)
    {
        //左の制限
        if (((transform.position.x - playerRadius < minBounds.x) && nv.x < 0) ||
        //右の制限
            ((transform.position.x + playerRadius > maxBounds.x) && nv.x > 0))
        {
            nv.x = 0;
        }

        // 下の制限
        if (((transform.position.y - playerRadius < minBounds.y) && nv.y < 0) ||
        // 上の制限
            ((transform.position.y + playerRadius > maxBounds.y) && nv.y > 0))
        {
            nv.y = 0;
        }

        return nv;
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible)
        {
            return;
        }

        health = Mathf.Max(health - damage, 0);
        if (health <= 0)
        {
            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
            return;
        }

        StartCoroutine(FlashCoroutine());
    }

    private IEnumerator FlashCoroutine()
    {
        isInvincible = true;
        float elapsedTime = 0f;
        float flashDuration = 0.5f;
        float flashInterval = 0.02f;

        while (elapsedTime < flashDuration)
        {
            sr.color = sr.color == originalColor ? flashColor : originalColor;
            yield return new WaitForSeconds(flashInterval);
            elapsedTime += flashInterval;
        }

        sr.color = originalColor;
        isInvincible = false;
    }
}
