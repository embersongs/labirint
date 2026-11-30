using UnityEngine;

/// <summary>
/// Двигает пулю в направлении синей стрелки (локальная ось Z / transform.forward).
/// Движение нефизическое, столкновения не проверяются.
/// </summary>
public class Bullet : MonoBehaviour
{
    [Header("Движение")]
    [SerializeField, Min(0f), Tooltip("Скорость полёта пули, единиц в секунду")]
    private float speed = 20f;

    [Header("Время жизни")]
    [SerializeField, Min(0.01f), Tooltip("Сколько секунд пуля существует до уничтожения")]
    private float lifetime = 5f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.position += transform.forward * (speed * Time.deltaTime);
    }

    private void OnValidate()
    {
        speed = Mathf.Max(0f, speed);
        lifetime = Mathf.Max(0.01f, lifetime);
    }
}
