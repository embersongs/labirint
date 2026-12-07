using UnityEngine;

/// <summary>
/// Физическая пуля: в момент спавна получает импульс в направлении синей стрелки
/// (локальная ось Z / transform.forward). Для работы нужен Rigidbody.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PhysicalBullet : MonoBehaviour
{
    [Header("Движение")]
    [SerializeField, Min(0f), Tooltip("Начальная скорость пули, единиц в секунду")]
    private float speed = 20f;

    [Header("Время жизни")]
    [SerializeField, Min(0.01f), Tooltip("Сколько секунд пуля существует до уничтожения")]
    private float lifetime = 5f;

    [Header("Взрыв")]
    [SerializeField, Tooltip("Префаб эффекта взрыва")]
    private GameObject explosive;

    [SerializeField, Min(0f), Tooltip("Насколько вынести взрыв из стены, единиц")]
    private float surfaceOffset = 0.2f;

    [SerializeField, Min(0f), Tooltip("Сколько секунд живёт эффект взрыва")]
    private float explosionLifetime = 2f;

    private Rigidbody rb;
    private bool exploded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        // VelocityChange задаёт именно начальную скорость, не зависящую от массы.
        rb.AddForce(transform.forward * speed, ForceMode.VelocityChange);
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (exploded)
        {
            return; // один взрыв на пулю, даже если коллайдеров несколько
        }

        exploded = true;

        // Для триггера скорость ещё не погашена; forward — запасной вариант.
        Vector3 direction = rb.velocity.sqrMagnitude > 0.01f
            ? rb.velocity.normalized
            : transform.forward;

        // Минус: выносим эффект из стены в сторону стрелка.
        Vector3 position = transform.position - direction * surfaceOffset;

        if (explosive != null)
        {
            GameObject effect = Instantiate(explosive, position, transform.rotation);
            Destroy(effect, explosionLifetime);
        }

        Destroy(gameObject);
    }

    private void OnValidate()
    {
        speed = Mathf.Max(0f, speed);
        lifetime = Mathf.Max(0.01f, lifetime);
        surfaceOffset = Mathf.Max(0f, surfaceOffset);
        explosionLifetime = Mathf.Max(0f, explosionLifetime);
    }
}
