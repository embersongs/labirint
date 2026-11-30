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

    private Rigidbody rb;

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

    private void OnValidate()
    {
        speed = Mathf.Max(0f, speed);
        lifetime = Mathf.Max(0.01f, lifetime);
    }
}
