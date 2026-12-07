using UnityEngine;

/// <summary>
/// Спавнит пули из заданной точки.
/// Одиночный режим стреляет по клику ЛКМ, автоматический — при зажатой ЛКМ
/// с частотой fireRate выстрелов в секунду. Перед выстрелом точка спавна
/// случайно поворачивается на угол spread и возвращается обратно.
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

    [Header("Рассеивание")]
    [SerializeField, Min(0f), Tooltip("Максимальный угол отклонения пули от точки спавна, градусы")]
    private float spread = 2f;

    private float nextShotTime;

    [SerializeField] private Recoil recoil;
    [SerializeField] private GameObject fireVFX;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shootSound;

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
        recoil.Fire();  

        GameObject effect = Instantiate(fireVFX, spawnPoint.position, transform.rotation, transform);
        audioSource.PlayOneShot(shootSound);
        Destroy(effect, 0.2f);

        if (bulletPrefab == null || spawnPoint == null)
            return;

        Quaternion originalRotation = spawnPoint.rotation;
        Vector2 spreadOffset = Random.insideUnitCircle * spread;
        spawnPoint.rotation = originalRotation * Quaternion.Euler(spreadOffset.y, spreadOffset.x, 0f);

        Instantiate(bulletPrefab, spawnPoint.position, spawnPoint.rotation);

        spawnPoint.rotation = originalRotation;
    }

    private void OnValidate()
    {
        fireRate = Mathf.Max(0.01f, fireRate);
        spread = Mathf.Max(0f, spread);
    }
}
