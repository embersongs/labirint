using UnityEngine;

public class Recoil : MonoBehaviour
{
    [Header("Сила отдачи")]
    [SerializeField] private float recoilX = 2f; // боковой разброс
    [SerializeField] private float recoilY = 4f; // подброс
    [SerializeField] private float recoilZ = 0.2f; // движение назад

    [Header("Скорость")]
    [SerializeField] private float snappiness = 20f;
    [SerializeField] private float returnSpeed = 12f;

    private Quaternion startLocalRotation;
    private Vector3 startLocalPosition;

    private Vector3 currentRotation;
    private Vector3 targetRotation;

    private Vector3 currentPositionOffset;
    private Vector3 targetPositionOffset;

    private void Awake()
    {
        // Запоминаем исходные значения объекта
        startLocalRotation = transform.localRotation;
        startLocalPosition = transform.localPosition;
    }

    private void Update()
    {
        float returnT = returnSpeed * Time.deltaTime;
        float recoilT = snappiness * Time.deltaTime;

        // Цель постепенно возвращается к нулю
        targetRotation = Vector3.Lerp(targetRotation, Vector3.zero, returnT);
        targetPositionOffset = Vector3.Lerp(
            targetPositionOffset, Vector3.zero, returnT);

        // Текущее значение плавно следует за целью
        currentRotation = Vector3.Lerp(currentRotation, targetRotation, recoilT);
        currentPositionOffset = Vector3.Lerp(
            currentPositionOffset, targetPositionOffset, recoilT);

        // Применяем отдачу поверх сохранённых исходных значений
        transform.localRotation =
            startLocalRotation * Quaternion.Euler(currentRotation);

        transform.localPosition =
            startLocalPosition + currentPositionOffset;
    }

    public void Fire()
    {
        float randomSide = Random.Range(-recoilX, recoilX);

        // Добавляем отдачу к целевому значению
        targetRotation += new Vector3(-recoilY, randomSide, 0f);
        targetPositionOffset += new Vector3(0f, 0f, -recoilZ);
    }
}