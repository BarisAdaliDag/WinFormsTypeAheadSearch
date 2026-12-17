# WinForms Type-Ahead Search (yazdıkça satıra git)

C# Windows Forms için liste ekranlarında **klavyeden yazdıkça ilgili satıra gitme** örneği.
Filtreleme yapmaz; örneğin 100 satırlık listede `K` yazınca K ile başlayan ilk satıra,
`KE` yazınca "Kedi" satırına gider.

## Özellikler

- Varsayılan olarak **ilk görünen kolonda** arar (istenirse başka kolon seçilebilir).
- **string** ve **int** değerlerde çalışır; başka türdeki hücreler aramada atlanır, hata vermez.
- Harfler arka arkaya yazılırsa birleşir (`K` → `KE` → `KED`), 1 sn beklenirse sıfırlanır.
- Aynı harfe tekrar basmak o harfle başlayan satırlar arasında dolaşır.
- Türkçe karakter uyumlu (`tr-TR`: i/İ, ı/I doğru eşleşir).
- Backspace son harfi siler, Esc aramayı temizler, Enter / çift tık seçer.

## Kullanım

`GridTypeAhead.cs` dosyasını projeye ekleyip:

```csharp
new GridTypeAhead(dataGridView1);
```

Grid'in `ReadOnly = true` olması önerilir.

## Klasörler

| Klasör | Açıklama |
|---|---|
| `Yeni/` | **Önerilen.** .NET 10 Windows Forms, Visual Studio tasarım ekranında (Designer) açılır. `TypeAheadWinForms.slnx` ile açın. |
| `TypeAheadDesigner/` | Klasik yapıda .NET Framework 4.0 sürümü (Designer dosyalı), eski Visual Studio'lar için. |
| `TypeAheadOrnek/` | İlk sürüm; formlar kodla oluşturulur. .NET 10 ve .NET 4.0 (`Net40/`) projeleri. |

Demo: Ana ekranda kutuya yazıp **L** butonuna basın; liste o satırda açılır, seçilen kaydın
değerleri ana ekrana doldurulur.
