# Шпаргалка: `print`, `Instantiate`, `Destroy`

Краткое описание трёх базовых команд Unity (`UnityEngine`), которые чаще всего нужны при работе с этим проектом.
Все три доступны внутри классов-наследников `MonoBehaviour` без дополнительных `using` (кроме `Instantiate`/`Destroy`, которые сами по себе статические методы `UnityEngine.Object`).

---

## 1. `print`

Выводит сообщение в консоль Unity. Это сокращение для `Debug.Log`.

```csharp
print("Уровень сгенерирован");
print($"Комнат: {roomCount}");
```

Что важно знать:

- `print` — метод-обёртка над `Debug.Log`, поэтому работает **только внутри `MonoBehaviour`**. В обычном C#-классе используйте `Debug.Log(...)`.
- В консоль попадает текст с указанием объекта, из которого вызван `print` (в отличие от `Debug.Log`, где указывается только скрипт).
- Сообщения видны в окне **Console** (`Window → General → Console`), а также в `Editor.log` при запуске в `-batchmode`.

Уровни логирования:

| Метод | Иконка в консоли | Когда использовать |
|---|---|---|
| `print(...)` / `Debug.Log(...)` | обычная | информационные сообщения |
| `Debug.LogWarning(...)` | жёлтый треугольник | подозрительные, но не фатальные ситуации |
| `Debug.LogError(...)` | красный | ошибки, которые ломают логику |

> Совет: тяжёлый `print` в `Update()` сильно замедляет игру и засоряет консоль — включайте такие логи только на время отладки.

---

## 2. `Instantiate`

Создаёт копию объекта (префаба, игрового объекта или компонента) во время выполнения.

```csharp
// 1. Простая копия в позиции оригинала
Instantiate(bulletPrefab);

// 2. Копия с позицией и поворотом
Instantiate(bulletPrefab, spawn.position, spawn.rotation);

// 3. Копия как дочерний объект (родитель задаётся явно)
Instantiate(bulletPrefab, spawn.position, spawn.rotation, spawnParent);

// 4. Копия с родителем, но без изменения локальных координат
Instantiate(bulletPrefab, spawnParent);

// 5. Обобщённая версия — сразу нужный тип, без приведения
Bullet bullet = Instantiate(bulletPrefab, spawn.position, spawn.rotation);
```

Основные перегрузки:

| Перегрузка | Назначение |
|---|---|
| `Instantiate(Object original)` | копия с локальными координатами оригинала |
| `Instantiate(Object original, Transform parent)` | копия как дочерний объект, координаты не меняются |
| `Instantiate(Object original, Vector3 position, Quaternion rotation)` | копия в мировой позиции и с поворотом |
| `Instantiate(Object original, Vector3 position, Quaternion rotation, Transform parent)` | копия в мировой позиции как дочерний объект |

Что важно знать:

- `Instantiate` **не** копирует ссылки на сцену у полей, если речь о префабе: ссылки на другие объекты сцены в префабе обычно `null`, их нужно проставлять после создания.
- Клонируются также все дочерние объекты и компоненты.
- Возвращаемое значение имеет тип `Object` (или `T` в обобщённой версии) — обычно его сразу приводят к нужному типу или передают дальше.
- Имя клона получает суффикс `(Clone)`.
- В этом проекте так спавнятся пули: см. `Assets/Scripts/Weapon.cs` — объект создаётся из дочерней точки `spawn`.
- Для физических пуль (`Assets/Scripts/PhysicalBullet.cs`) после `Instantiate` импульс задаётся через `Rigidbody.AddForce(..., ForceMode.VelocityChange)`, поэтому префаб обязан иметь `Rigidbody`.

Пример из практики:

```csharp
public GameObject bulletPrefab;
public Transform spawn;

void Fire()
{
    GameObject bullet = Instantiate(bulletPrefab, spawn.position, spawn.rotation);
    bullet.GetComponent<Rigidbody>().AddForce(spawn.forward * 30f, ForceMode.VelocityChange);
    print("Выстрел");
}
```

---

## 3. `Destroy`

Удаляет объект или компонент.

```csharp
// Удалить игровой объект целиком (со всеми дочерними объектами и компонентами)
Destroy(gameObject);

// Удалить только компонент
Destroy(GetComponent<Rigidbody>());

// Удалить с задержкой в секундах
Destroy(bullet, 2f);

// Удалить другой объект
Destroy(target);
```

Что важно знать:

- Удаление происходит **не сразу**, а в конце текущего кадра. До этого объект ещё существует, и обращение к нему может сработать (или дать `MissingReferenceException` после удаления).
- Если нужно убрать объект немедленно (обычно только в редакторе), есть `DestroyImmediate(...)`. В рантайме его использовать не рекомендуется — это может сломать внутреннее состояние Unity.
- `Destroy(gameObject)` уничтожает и сам объект, и всех его потомков. `Destroy(component)` убирает только компонент, объект остаётся.
- Уничтожение объекта не обнуляет ваши переменные-ссылки: они становятся «мёртвыми», и проверка `if (obj != null)` вернёт `false` (перегрузка оператора `==`/`!=` у `UnityEngine.Object`).
- В этом проекте пули удаляют себя сами по истечении времени жизни — см. `Assets/Scripts/Bullet.cs` и `Assets/Scripts/PhysicalBullet.cs`.

Пример: пуля с самоуничтожением

```csharp
public float lifetime = 2f;

void Start()
{
    Destroy(gameObject, lifetime);
}
```

---

## Итог

| Команда | Что делает | Где применять |
|---|---|---|
| `print` | пишет сообщение в Console | отладка, контроль выполнения |
| `Instantiate` | создаёт копию объекта/префаба | спавн пуль, врагов, эффектов |
| `Destroy` | удаляет объект или компонент (в конце кадра) | уборка пуль, удаление целей |

Все три метода — часть `UnityEngine` и рассчитаны на работу внутри `MonoBehaviour`. Подробности: [документация Unity](https://docs.unity3d.com/2021.3/Documentation/ScriptReference/Object.Instantiate.html).
