# C# Temel Kavramlar Notları

## Struct

- Değer tipidir (**value type**).
- Genellikle küçük ve basit veri yapıları için kullanılır.
- Çoğunlukla stack üzerinde tutulur.
- Kalıtım (**inheritance**) desteklemez.
- `new` kullanmadan da oluşturulabilir.

```csharp
struct Point
{
    public int X;
    public int Y;
}
```

**Özet:** Hafif ve performans odaklı veri yapıları için uygundur.

---

## Class

- Referans tipidir (**reference type**).
- Nesne heap üzerinde tutulur.
- OOP'nin temel yapılarındandır.
- Kalıtım, polymorphism ve encapsulation gibi özellikleri destekler.
- Büyük ve karmaşık yapılar için uygundur.

```csharp
class Person
{
    public string Name;
}
```

**Özet:** Esnek, genişletilebilir ama struct'a göre daha maliyetli olabilir.

---

## Static Class

- `static` olarak tanımlanan sınıftır.
- Bu sınıftan instance/nesne oluşturulamaz.
- İçindeki tüm üyeler static olmak zorundadır.
- Genellikle helper, utility veya ortak işlemler için kullanılır.

```csharp
static class MathHelper
{
    public static int Add(int a, int b)
    {
        return a + b;
    }
}
```

**Özet:** Nesne oluşturmadan kullanılacak ortak metotlar için uygundur.

---

## Static Method

- Sınıfa aittir, instance'a ait değildir.
- Nesne oluşturmadan doğrudan sınıf adı üzerinden çağrılır.
- Ortak işlemler için kullanılır.

```csharp
int result = MathHelper.Add(2, 3);
```

**Özet:** Instance verisine ihtiyaç duymayan metotlarda kullanılır.

---

## Static Property

- Sınıfa ait property'dir.
- Tüm instance'lar için ortaktır.
- Global ayarlar veya ortak değerler için kullanılabilir.

```csharp
class Config
{
    public static string AppName { get; set; }
}
```

```csharp
Config.AppName = "My Application";
Console.WriteLine(Config.AppName);
```

**Özet:** Sınıf seviyesinde ortak property tanımlamak için kullanılır.

---

## Static Field in a Class

- Sınıfa ait field'dır.
- Tüm nesneler için tek bir kopyası vardır.
- Bütün instance'lar aynı static field değerini görür.

```csharp
class Counter
{
    public static int Count = 0;
}
```

```csharp
Counter.Count++;
Console.WriteLine(Counter.Count);
```

**Özet:** Paylaşılan veri tutmak için kullanılır.

---

## Value Type & Reference Type

### Value Type

- Değer doğrudan tutulur.
- Atama yapıldığında değer kopyalanır.
- Örnekler: `int`, `double`, `bool`, `char`, `struct`, `enum`.

```csharp
int a = 5;
int b = a;

b = 10;

Console.WriteLine(a); // 5
Console.WriteLine(b); // 10
```

Burada `b`, `a` değerinin kopyasını alır. `b` değiştiğinde `a` etkilenmez.

### Reference Type

- Nesnenin kendisi heap'te tutulur.
- Değişkende nesnenin referansı/adresi tutulur.
- Atama yapıldığında referans kopyalanır.
- Örnekler: `class`, `string`, `array`, `interface`, `delegate`.

```csharp
class Person
{
    public string Name;
}

Person p1 = new Person();
p1.Name = "Ali";

Person p2 = p1;
p2.Name = "Veli";

Console.WriteLine(p1.Name); // Veli
Console.WriteLine(p2.Name); // Veli
```

Burada `p1` ve `p2` aynı nesneyi gösterir.

**Özet:**

| Tür | Davranış | Örnek |
|---|---|---|
| Value Type | Değer kopyalanır | `int`, `struct` |
| Reference Type | Referans kopyalanır | `class`, `array` |

---

## Stack & Heap

### Stack

- Hızlıdır.
- Genellikle küçük ve kısa ömürlü veriler burada tutulur.
- Method scope'u bittiğinde stack'teki veriler temizlenir.
- Value type değişkenler çoğunlukla burada tutulur.

### Heap

- Daha büyük ve dinamik nesneler için kullanılır.
- Reference type nesneler burada tutulur.
- Garbage Collector tarafından temizlenir.

**Basit özet:**

| Bellek Alanı | Özellik | Genellikle Ne Tutulur? |
|---|---|---|
| Stack | Hızlı, scope'a bağlı | Local value type değişkenler |
| Heap | Daha esnek, GC temizler | Class nesneleri |

> Not: "Struct her zaman stack'tedir" demek tam doğru değildir. Struct bir class'ın field'ıysa heap üzerinde de bulunabilir. Ancak temel seviyede struct/value type genelde stack ile ilişkilendirilir.

---

## Double Lock Pattern

Double lock pattern, özellikle Singleton gibi yapılarda thread-safe instance oluşturmak için kullanılır.

Amaç:

- Aynı anda birden fazla thread geldiğinde birden fazla instance oluşmasını engellemek.
- Gereksiz `lock` kullanımını azaltmak.

```csharp
class Singleton
{
    private static Singleton _instance;
    private static readonly object _lock = new object();

    private Singleton()
    {
    }

    public static Singleton Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new Singleton();
                    }
                }
            }

            return _instance;
        }
    }
}
```

### Neden iki kez kontrol edilir?

```csharp
if (_instance == null)
```

İlk kontrol, instance zaten oluşturulduysa `lock` bloğuna girmemek içindir.

```csharp
lock (_lock)
{
    if (_instance == null)
    {
        _instance = new Singleton();
    }
}
```

İkinci kontrol, aynı anda bekleyen başka bir thread'in tekrar instance oluşturmasını engeller.

### Modern Alternatif

C#'ta çoğu durumda `Lazy<T>` kullanmak daha temiz ve güvenlidir.

```csharp
class Singleton
{
    private static readonly Lazy<Singleton> _instance =
        new Lazy<Singleton>(() => new Singleton());

    private Singleton()
    {
    }

    public static Singleton Instance => _instance.Value;
}
```

**Özet:** Double lock pattern thread-safe Singleton için kullanılır; modern C#'ta `Lazy<T>` daha çok tercih edilir.
