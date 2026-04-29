# Abstract Factory: Interface, Product ve Factory Katmanları

Bu notlar; **Interface**, **Product Interface**, **Concrete Product**, **Abstract Factory** ve **Concrete Factory** kavramlarının hangi durumda ve hangi katmanda kullanılacağını açıklar.

---

## 1. Interface Nedir?

Interface, bir sınıfın dış dünyaya verdiği **sözleşmedir**. Yani şunu söyler:

> Benimle çalışan biri şu özellikleri/metotları kullanabilir.

Örneğin:

```csharp
public interface IButton
{
    void Render();
}
```

Bu interface şunu söyler:

> `IButton` olan her şey render edilebilir.

Burada `Render()` metodunun nasıl çalışacağı yazmaz. Sadece böyle bir davranışın var olduğu söylenir.

Interface içinde sadece fonksiyon olmak zorunda değildir. C# interface içinde şunlar tanımlanabilir:

- Method
- Property
- Event

Örneğin:

```csharp
public interface IButton
{
    string Text { get; set; }

    void Render();

    void Click();
}
```

Interface içine, o nesneyi kullanacak kişinin bilmesi gereken **ortak davranışlar** koyulmalıdır.

Örneğin bir button için dışarıdan önemli olan şeyler şunlar olabilir:

```csharp
public interface IButton
{
    string Text { get; set; }

    void Render();

    void Click();
}
```

Çünkü bir button:

- Bir yazıya sahip olabilir.
- Ekrana çizilebilir.
- Tıklanabilir.

Ancak aşağıdaki gibi görsel detayların interface içinde tanımlanması genelde doğru değildir:

```csharp
public interface IButton
{
    string BackgroundColor { get; set; }
    string BorderRadius { get; set; }
    string ShadowColor { get; set; }

    void Render();
}
```

Çünkü her button aynı görsel detaylara sahip olmak zorunda değildir. Farklı button implementasyonları farklı görsel detaylara sahip olabilir.

---

## 2. Product Interface Nedir?

Product Interface, üretilecek nesnenin ortak tipidir.

Örneğin:

```csharp
public interface IButton
{
    void Render();
}
```

Burada `IButton`, bir **Product Interface** örneğidir. Çünkü factory'nin üreteceği ürünlerden biri `Button`'dır.

Başka bir product interface örneği:

```csharp
public interface ICheckbox
{
    void Render();

    void Check();

    void Uncheck();
}
```

---

## 3. Concrete Product Nedir?

Concrete Product, interface'in gerçek implementasyonudur.

Yani:

```text
Interface        -> Ne yapılabilir?
Concrete Product -> Bu iş nasıl yapılır?
```

Örneğin:

```csharp
public class LightButton : IButton
{
    public void Render()
    {
        Console.WriteLine("Rendering a light themed button.");
    }
}
```

```csharp
public class DarkButton : IButton
{
    public void Render()
    {
        Console.WriteLine("Rendering a dark themed button.");
    }
}
```

İkisi de `IButton` interface'ini implement eder ama davranışları farklıdır.

Concrete Product içine genelde şunlar koyulur:

- Gerçek method gövdeleri
- Nesnenin kendi state'i
- Constructor
- Private field'lar
- O sınıfa özel davranış detayları

Örneğin:

```csharp
public class LightButton : IButton
{
    private readonly string _backgroundColor;
    private readonly string _textColor;

    public string Text { get; set; }

    public LightButton(string text)
    {
        Text = text;
        _backgroundColor = "White";
        _textColor = "Black";
    }

    public void Render()
    {
        Console.WriteLine($"Light Button: {Text}");
        Console.WriteLine($"Background: {_backgroundColor}");
        Console.WriteLine($"Text Color: {_textColor}");
    }

    public void Click()
    {
        Console.WriteLine($"{Text} button clicked.");
    }
}
```

Bu örnekte `Text`, `Render()` ve `Click()` dış dünyayı ilgilendirdiği için interface içinde bulunabilir.

Ancak `_backgroundColor` ve `_textColor` gibi detaylar sadece `LightButton` sınıfının iç detayıdır. Bu sebeple private tanımlanır ve interface'e koyulması zorunlu değildir.

---

## 4. Abstract Factory Nedir?

Abstract Factory de bir interface'tir. Ancak bu sefer ürünün değil, **ürün ailesini üreten factory'nin sözleşmesidir**.

Örneğin:

```csharp
public interface IUIFactory
{
    IButton CreateButton(string text);

    ICheckbox CreateCheckbox(string label);
}
```

Bu örnekte `IUIFactory` şunu söyler:

> Ben UI component üreten bir factory'yim. Button ve Checkbox üretebilirim.

Burada dikkat edilmesi gereken nokta, factory interface'in concrete sınıfları değil, interface tiplerini döndürmesidir.

Yani doğru kullanım:

```csharp
public interface IUIFactory
{
    IButton CreateButton(string text);

    ICheckbox CreateCheckbox(string label);
}
```

Yanlış veya bağımlılığı artıran kullanım:

```csharp
public interface IUIFactory
{
    LightButton CreateButton(string text);

    LightCheckbox CreateCheckbox(string label);
}
```

Çünkü bu durumda `IUIFactory`, Light theme detayını bilmiş olur.

---

## 5. Concrete Factory Class Nedir?

Concrete Factory, Abstract Factory interface'ini implement eden gerçek factory sınıfıdır.

Örneğin:

```csharp
public class LightUIFactory : IUIFactory
{
    public IButton CreateButton(string text)
    {
        return new LightButton(text);
    }

    public ICheckbox CreateCheckbox(string label)
    {
        return new LightCheckbox(label);
    }
}
```

```csharp
public class DarkUIFactory : IUIFactory
{
    public IButton CreateButton(string text)
    {
        return new DarkButton(text);
    }

    public ICheckbox CreateCheckbox(string label)
    {
        return new DarkCheckbox(label);
    }
}
```

Burada:

- `LightUIFactory`, light ailesine ait nesneleri üretir.
- `DarkUIFactory`, dark ailesine ait nesneleri üretir.

Concrete Factory içine genelde şunlar koyulur:

- Hangi concrete sınıfın oluşturulacağı
- Nesne oluşturmak için gereken constructor parametreleri
- Theme/config gibi üretim detayları
- Aynı aileye ait nesneleri birlikte üretme mantığı

Örneğin:

```csharp
public class DarkUIFactory : IUIFactory
{
    public IButton CreateButton(string text)
    {
        return new DarkButton(text);
    }

    public ICheckbox CreateCheckbox(string label)
    {
        return new DarkCheckbox(label);
    }
}
```

Factory'nin temel görevi şudur:

> Nesne üretmek.

İş kurallarını mümkün olduğunca ilgili service/class tarafında tutmak daha doğrudur.

---

## Özet

| Soru | Nereye koyulmalı? |
|---|---|
| Bu nesne dışarıdan hangi davranışlar ile kullanılacak? | Interface |
| Bu davranışın gerçek kodu nasıl çalışacak? | Concrete Product |
| Hangi ürün ailesi üretilebilir? | Abstract Factory Interface |
| Gerçekte hangi sınıflar üretilecek? | Concrete Factory |
| Nesneye özel private değişkenler nerede olur? | Concrete Product |
| `new LightButton()` nerede olur? | Concrete Factory |
| Client kod hangi sınıfı bilmeli? | Genelde interface |
| Client kod `LightButton` bilmeli mi? | Genelde hayır |

---

## Örnek Kullanım

Uygulamada yapılmak istenen:

```csharp
var button = factory.CreateButton("Save");
button.Render();
```

Burada uygulamanın button'ın hangi renk olduğunu bilmesine gerek yoktur.

Bu durumda interface şöyle olabilir:

```csharp
public interface IButton
{
    string Text { get; }

    void Render();
}
```

### Concrete Product

```csharp
public class LightButton : IButton
{
    public string Text { get; }

    public LightButton(string text)
    {
        Text = text;
    }

    public void Render()
    {
        Console.WriteLine($"Light Button rendered with text: {Text}");
    }
}
```

```csharp
public class DarkButton : IButton
{
    public string Text { get; }

    public DarkButton(string text)
    {
        Text = text;
    }

    public void Render()
    {
        Console.WriteLine($"Dark Button rendered with text: {Text}");
    }
}
```

### Factory Interface

```csharp
public interface IUIFactory
{
    IButton CreateButton(string text);
}
```

### Concrete Factories

```csharp
public class LightUIFactory : IUIFactory
{
    public IButton CreateButton(string text)
    {
        return new LightButton(text);
    }
}
```

```csharp
public class DarkUIFactory : IUIFactory
{
    public IButton CreateButton(string text)
    {
        return new DarkButton(text);
    }
}
```

### Client Kod

```csharp
public class Page
{
    private readonly IUIFactory _uiFactory; // Önemli nokta

    public Page(IUIFactory uiFactory)
    {
        _uiFactory = uiFactory;
    }

    public void Render()
    {
        IButton saveButton = _uiFactory.CreateButton("Save");

        saveButton.Render();
    }
}
```

`Page` sınıfı `LightUIFactory` veya `DarkUIFactory` bilmez. Sadece `IUIFactory` bilir. Bu sayede theme değiştirmek kolaylaşır.

---

## Katmanlı Örnek

```text
Contracts/Interfaces
    IButton
    ICheckbox
    IUIFactory

Products/Components
    LightButton
    DarkButton
    LightCheckbox
    DarkCheckbox

Factories
    LightUIFactory
    DarkUIFactory

Application/Program
    Factory seçilir ve kullanılır
```

Örnek dosya yapısı:

```text
UI/
├── Contracts/
│   ├── IButton.cs
│   ├── ICheckbox.cs
│   └── IUIFactory.cs
│
├── Components/
│   ├── LightButton.cs
│   ├── DarkButton.cs
│   ├── LightCheckbox.cs
│   └── DarkCheckbox.cs
│
├── Factories/
│   ├── LightUIFactory.cs
│   └── DarkUIFactory.cs
│
└── Program.cs
```

---

## Kurallar

### 1. Interface küçük olsun

Kötü örnek:

```csharp
public interface IUIComponent
{
    void Render();
    void Click();
    void Check();
    void Uncheck();
    void Select();
    void Drag();
    void Resize();
}
```

Her component yukarıdakilerin hepsini yapmayabilir.

Daha iyi:

```csharp
public interface IRenderable
{
    void Render();
}
```

```csharp
public interface IClickable
{
    void Click();
}
```

```csharp
public interface ICheckable
{
    void Check();

    void Uncheck();
}
```

Sonra Button şöyle olabilir:

```csharp
public class LightButton : IRenderable, IClickable
{
    public void Render()
    {
        Console.WriteLine("Render light button");
    }

    public void Click()
    {
        Console.WriteLine("Click light button");
    }
}
```

### 2. Interface implementation detayı bilmemeli

Kötü örnek:

```csharp
public interface IButton
{
    void RenderWithDarkTheme();
}
```

İyi örnek:

```csharp
public interface IButton
{
    void Render();
}
```

Dark mı light mı olduğu concrete sınıfın detayıdır.

### 3. Interface client'ın ihtiyacına göre şekillenir

Client sadece render edecekse interface içinde `Render()` yeterli olabilir.

Client text bilgisini de kullanacaksa interface'e property eklenebilir.

### 4. Concrete class gerçek işi yapar

Interface davranışın imzasını tutar, concrete class ise gerçek method gövdelerini içerir.

### 5. Factory `new` işlemini saklar

Client kod şunu yapmak yerine:

```csharp
var button = new DarkButton("Save");
```

şunu yapmalıdır:

```csharp
var button = factory.CreateButton("Save");
```

Böylece client kod concrete sınıfa bağımlı olmaz.

---

## Ne Zaman Interface Kullanılmalı?

Şu durumlarda interface kullanmak mantıklıdır:

- [ ] Aynı davranışın farklı implementasyonları olacaksa
- [ ] Testlerde mock/fake nesne kullanmak istiyorsan
- [ ] Client kodu concrete sınıftan bağımsız yapmak istiyorsan
- [ ] Birden fazla sınıf aynı sözleşmeyi paylaşacaksa
- [ ] Factory pattern kullanıyorsan

Şu durumlarda interface şart değildir:

- [ ] Sadece tek bir sınıf var ve değişmeyecekse
- [ ] Dışarıdan soyutlama ihtiyacı yoksa
- [ ] Sınıf sadece basit veri taşıyorsa
- [ ] Fazladan abstraction kodu karmaşıklaştırıyorsa

Örneğin bu sınıf için interface şart değildir:

```csharp
public class User
{
    public int Id { get; set; }

    public string Name { get; set; }
}
```

Ancak şu kullanım mantıklı olabilir:

```csharp
public interface IEmailSender
{
    void Send(string to, string subject, string body);
}
```

Çünkü farklı implementasyonlar olabilir:

```csharp
public class SmtpEmailSender : IEmailSender
{
    public void Send(string to, string subject, string body)
    {
        Console.WriteLine("Sending email with SMTP");
    }
}
```

```csharp
public class FakeEmailSender : IEmailSender
{
    public void Send(string to, string subject, string body)
    {
        Console.WriteLine("Fake email sent for test");
    }
}
```
