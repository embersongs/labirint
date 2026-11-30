using UnityEngine;

/// <summary>
/// Спавнит пули из заданной точки.
/// Одиночный режим стреляет по клику ЛКМ, автоматический — при зажатой ЛКМ
/// с частотой fireRate выстрелов в секунду.
/// </summary>
public class Weapon : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField, Tooltip("Префаб пули")]
    private GameObject bulletPrefab;

    [SerializeField, Tooltip("Точка спавна пули. Её синяя стрелка (forward) задаёт направление полёта")]
    private Transform spawnPoint;

    [Header("Стрельба")]
    [SerializeField, Tooltip("Стрелять очередью при зажатой ЛКМ")]
    private bool automatic;

    [SerializeField, Min(0.01f), Tooltip("Скорострельность в автоматическом режиме, выстрелов в секунду")]
    private float fireRate = 10f;

    private float nextShotTime;

    private void Awake()
    {
        if (bulletPrefab == null)
            Debug.LogError("[Weapon] Не назначен префаб пули.", this);

        if (spawnPoint == null)
            Debug.LogError("[Weapon] Не назначена точка спавна пули.", this);
    }

    private void Update()
    {
        if (automatic)
        {
            if (Input.GetMouseButton(0) && Time.time >= nextShotTime)
            {
                Fire();
                nextShotTime = Time.time + 1f / Mathf.Max(0.01f, fireRate);
            }
        }
        else if (Input.GetMouseButtonDown(0))
        {
            Fire();
        }
    }

    private void Fire()
    {
        if (bulletPrefab == null || spawnPoint == null)
            return;

        Instantiate(bulletPrefab, spawnPoint.position, spawnPoint.rotation);
    }

    private void OnValidate()
    {
        fireRate = Mathf.Max(0.01f, fireRate);
    }
}
