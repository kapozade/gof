# GoF Notları

## 1. Singleton Mantığı

Büyük bir projede, bir nesneden birden fazla kez üretilmesini engellemek için kullanılır.

Örneğin yalnızca **1 tane logger** vardır ve bunun fazlası kimse tarafından üretilemez. Kullanıcılar bu logger'a **instance** üzerinden erişir ve bu nesne ortak kullanılmalıdır.

Dışarıdan yeni bir logger üretilmesini engellemek için **constructor `private`** tanımlanır.

## 2. Thread-Safe

Bir thread'i aynı anda birden çok kişi kullandığında, oluşturulmaması gereken miktarda instance üretilebilir.

Bunun önüne geçmek için `Lazy<T>` kullanılır.

`Lazy<T>`, ilk ihtiyaç anında güvenli şekilde instance'ı oluşturur.

---

## 3. Factory Method

Örneğin `new` ile her yerde aynı şeyleri tekrar tekrar tanımlamak yerine, o anki senaryo gereksinimlerine bağlı olarak nesneler üretilir. Böylece gereksiz tanımlamadan kaçınılmış olur.

### Örnekler

- Kullanıcı seçimine göre ödeme
- Kullanıcı seçimine göre kargo
- Dosya uzantısına göre parser
- Depoya göre stok tipi

Nesne türleri değişse de senaryoyu oluşturan kod aynı kalır.

> Bizim şeklin alanını hesaplayacak ödevimizde bu method kullanılabilir.

Bu şekilde yeni tür eklemek kolaylaşır.

### Kötü yaklaşım örneği

```csharp
Shape s;

if (type == "circle")
    s = new Circle();
else if (type == "square")
    s = new Square();
else
    s = new Triangle();
```

Bu haliyle kod her yere yayılırsa iyi olmaz. Bu yüzden **Factory Method** kullanılır.

---

## Ortak Interface

```csharp
public interface IShape
{
    double Area();
}
```

## Sınıflar

```csharp
using System;

public class Circle : IShape
{
    private double _radius;

    public Circle(double radius)
    {
        _radius = radius;
    }

    public double Area()
    {
        return Math.PI * _radius * _radius;
    }
}

public class Square : IShape
{
    private double _side;

    public Square(double side)
    {
        _side = side;
    }

    public double Area()
    {
        return _side * _side;
    }
}

public class Triangle : IShape
{
    private double _base;
    private double _height;

    public Triangle(double @base, double height)
    {
        _base = @base;
        _height = height;
    }

    public double Area()
    {
        return (_base * _height) / 2;
    }
}
```

## Factory Sınıfı

```csharp
using System;

public static class ShapeFactory
{
    public static IShape CreateShape(string shapeType)
    {
        switch (shapeType.ToLower())
        {
            case "circle":
                return new Circle(5);
            case "square":
                return new Square(4);
            case "triangle":
                return new Triangle(6, 3);
            default:
                throw new ArgumentException("Undefined shape");
        }
    }
}
```

## Kullanım

```csharp
class Program
{
    static void Main()
    {
        IShape shape1 = ShapeFactory.CreateShape("circle");
        IShape shape2 = ShapeFactory.CreateShape("square");
        IShape shape3 = ShapeFactory.CreateShape("triangle");

        Console.WriteLine($"Circle Area: {shape1.Area()}");
        Console.WriteLine($"Square Area: {shape2.Area()}");
        Console.WriteLine($"Triangle Area: {shape3.Area()}");
    }
}
```

---

## Ne Zaman Kullanılmamalı?

- Sadece basit bir nesne üretiliyorsa
- Oluşturma mantığı gerçekten çok basitse
- Ekstra sınıf eklemek gereksiz karmaşa yaratıyorsa
- `new` kullanımı problem oluşturmuyorsa

---

## Örnek Kullanım Alanları

- **Logger Factory**
  ```csharp
  var logger = LoggerFactory.Create(...);
  ```
  Burada factory, uygun logger nesnesini döner.

- **Database Connection Factory**
  ```csharp
  DbProviderFactory.CreateConnection()
  ```
  SQL Server mı, Oracle mı, başka provider mı olduğuna göre uygun nesne üretilir.

- **File.Create()**
  Dosya nesnesini veya stream yapısını üretir.

- **HttpClientFactory**
  ASP.NET Core tarafında çok bilinir. `IHttpClientFactory`, uygun `HttpClient` örnekleri üretir.

- **Task.Run(...)**
  Bir işin çalıştırılması için uygun task nesnesi oluşturulmasına yardım eder.

- **UI framework'lerde control creation**
  Buton, textbox, dialog gibi nesneler çoğu zaman doğrudan değil, framework'ün kendi factory benzeri mekanizmalarıyla gelir.

- **Oyun motorları**
  Düşman, mermi, efekt gibi nesneler çoğu zaman bir factory ile yaratılır.

  Örnek:
  - `EnemyFactory`
  - `WeaponFactory`
  - `ParticleFactory`

---

## Constructor

Sınıftan nesne oluşurken çalışan özel metottur.

Örneğin:

```csharp
var obj = new Logger();
```

Bu satır çalışırken, `Logger` sınıfındaki constructor çalışır.
