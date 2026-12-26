# SHUTTER

**Tek silahın ışık. Tek düşmanın da o.**

Lanetli bir Mısır müzesinde geçen, kuş bakışı 2D gizlilik oyunu. Elinde silah yok, yalnızca bir flaş makinesi var:
flaş muhafızları sersemletir, mühürlü kapıları açar, mermileri havada yok eder. Emanetleri topla, Firavun Kapısı'ndan çık.

> CSE 4213 Game Programming, dönem projesi, **2D track** · Unity 6.3 LTS (6000.3.31f1), URP 2D

![Ana menü](docs/menu.jpg)

| | |
|---|---|
| ![Oynanış](docs/oynanis.jpg) | ![Horus Nöbetçisi](docs/nobetci.jpg) |
| ![Bölüm seçimi](docs/bolumler.jpg) | ![Bitiş ekranı](docs/bitis.jpg) |

## Geliştiriciler

- [@tahaparlak](https://github.com/tahaparlak)
- [@GulseDemirturk](https://github.com/GulseDemirturk)

## Çalıştırma

**Oyunu oynamak:** `SHUTTER.exe` dosyasını çalıştır (Windows 10/11, 64 bit). Yanındaki klasör ve DLL'lerden ayırma.

**Projeyi açmak:**
1. Unity Hub ile **6000.3.31f1** sürümünde aç.
2. `Assets/_Project/Scenes/MainMenu.unity` sahnesini aç ve Play'e bas.
3. Windows sürümü almak için: `SHUTTER > 4 - Windows Build Al` (çıktı: `Builds/Windows/`).

Testler: `Window > General > Test Runner > EditMode > Run All` (39 test).

## Kontroller

| Eylem | Klavye ve fare | Oyun kolu |
|---|---|---|
| Yürü | WASD / ok tuşları | Sol çubuk |
| Makineyi çevir | Fare | Sağ çubuk |
| Flaş | Sol tık / Boşluk | RT |
| Para at (dikkat dağıt) | Sağ tık / Q | LT |
| Sessiz yürü | Shift / Ctrl | LB |
| Feneri aç, söndür | F | Y |
| Duraklat | Esc / P | Start |
| Yapay zekâ ekranı (demo için) | F1 | |

## Kurallar

- Bölümdeki **bütün emanetleri** topla; Firavun Kapısı açılır. Canın biterse bölüm baştan başlar.
- **Işık seni ele verir.** Mangal, ay ışığı ve fenerin görünürlüğünü artırır. Sol alttaki göz durumunu gösterir.
- **Ses de ele verir.** Koşar adım, flaş ve atılan para duyulur; duvar sesi boğar, Shift adım sesini keser.
- Flaşın şarjı vardır: zamanla dolar, yağ kandilleri hızlandırır.
- Puan: emanet 500; süre en çok 1500; gizlilik 2000 − 400 × fark edilme; can 1000 − 250 × hasar; fotoğraf başına 50.
  Not (S, A, B, C, D) süre, gizlilik ve can puanına göre verilir; zorluk çarpanı notu şişirmez.
- Üç zorluk, üç bölüm, 12 başarım ve her salonu rastgele kurulan **Sonsuz Gece** modu vardır.

## Rubrik eşleştirmesi

| Kriter | Oyundaki karşılığı | Bakılacak yer |
|---|---|---|
| NPC ve AI (25) | 3 düşman tipi, durum makinesi, görüş (mesafe + açı + Raycast2D) ve işitme, A* yol bulma, ScriptableObject ile ayarlanan değerler | `Scripts/AI` |
| Oyuncu kontrolü (15) | Input System, ivmeli hareket, flaş tuşunu kısa süre hatırlama (input buffer), kamera takibi ve sarsıntı | `Scripts/Player`, `Scripts/Feedback` |
| Oyun döngüsü (10) | Menü, duraklatma, kazanma, kaybetme, yeniden başlatma, kayıt | `Scripts/Core` |
| Bölüm tasarımı (10) | Zorlaşan 3 Tilemap bölümü, kestirme kapılar, oyun içinde öğretici | `Levels`, `Scripts/Level` |
| Fizik ve etkileşim (8) | Rigidbody2D, katman matrisi; kapı, diken, mermi, para, toplananlar | `Scripts/Interactables` |
| UI ve HUD (8) | Olaylarla güncellenen HUD, ayarlar, klavye ve kol ile gezinme, her ekran oranı | `Scripts/UI` |
| Görsel ve animasyon (7) | Animator blend tree'leri, 2D ışık ve gölge, normal haritalar, parçacık, post-processing | `Animations`, `Shaders` |
| Ses (5) | 38 efekt, menü müziği, tehlikeye göre katman açılan oyun müziği, ses ayarları | `Scripts/Audio` |
| Mimari ve Git (7) | Olay tabanlı sistemler, arayüzler, obje havuzu, assembly tanımları, birim testler | `Scripts`, `Tests` |
| Build (5) | Tek menü komutuyla Windows build'i | `Editor/ShutterBuild.cs` |

Yollar `Assets/_Project/` altındadır.

## Yapay zekâ nasıl çalışıyor?

Düşmanın her davranışı ayrı bir durum sınıfıdır (`Enter`, `Tick`, `Exit`). `StateMachine` aynı anda yalnızca birini çalıştırır.

```mermaid
stateDiagram-v2
    direction LR
    Devriye --> Araştırma: ses duydu / şüphelendi
    Devriye --> Kovalama: tam fark etti
    Araştırma --> Kovalama: gördü
    Araştırma --> Devriye: bir şey yok
    Kovalama --> Saldırı: menzilde
    Saldırı --> Kovalama: uzaklaştı
    Kovalama --> Arama: gözden kaybetti
    Arama --> Kovalama: buldu
    Arama --> Devriye: süre doldu
    Kovalama --> Sersem: flaş
    Sersem --> Arama: ayıldı
```

| Düşman | Davranış |
|---|---|
| **Anubis Muhafızı** | Yukarıdaki döngü. Oyuncuyu görünce yakındakileri uyarır. |
| **Firavun Hayaleti** | Mesafesini koruyup ateş eder, oyuncunun gideceği yeri hesaplayarak nişan alır; flaşta veya dibine girilince kaçar. |
| **Horus Nöbetçisi** | Bakıldığı sürece taştır. Oyuncu başka yöne dönünce koşar. |

Oyunda **F1** düşmanların o anki durumunu, fark etme oranını ve A* yolunu canlı gösterir.

## Kullanılan algoritmalar

| Algoritma | Ne işe yarıyor | Dosya |
|---|---|---|
| A* (8 yön, octile sezgisel, ikili yığın) | Düşmanların en kısa yolu | `AI/Pathfinding/AStarPathfinder.cs`, `BinaryHeap.cs` |
| İp çekme (görüş hattıyla sadeleştirme) | Yolu köşeli değil doğal yapmak | `AI/Pathfinding/PathGrid.cs` |
| Kademeli algılama | Mesafe × ışık × zorluk ile dolan fark etme | `AI/Perception/EnemySenses.cs` |
| Işık maruziyeti | Oyuncunun ne kadar aydınlıkta olduğu | `Stealth/LightExposure.cs` |
| BSP (ikili uzay bölme) | Sonsuz Gece'nin rastgele salonları; aynı tohum aynı harita | `Level/LevelGenerator.cs` |
| BFS | Haritada her emanete ve çıkışa ulaşılabildiğini doğrulama | `Level/LevelValidator.cs` |
| 47'lik otomatik karo | Duvar kenar ve köşelerini kendiliğinden seçme | `Level/AutoTile.cs` |
| Karplus-Strong, Schroeder yankısı | Ud, arp ve taş salon sesi | `Editor/Builders/Synth.cs` |

## Proje yapısı

```
Assets/_Project/
  Scripts/    AI, Audio, Core, Feedback, Interactables, Level, Lighting, Player, Stealth, UI
  Levels/     Metin dosyası bölüm haritaları (P oyuncu, G muhafız, R emanet, E çıkış...)
  Editor/     Görsel, prefab ve sahneleri kuran araçlar (SHUTTER menüsü)
  Tests/      EditMode testleri
ArtSource/    Görselleri üreten çizim kodu
```

Bölüm değiştirmek için `Levels/` altındaki metni düzenle, sonra `SHUTTER > 2 - Yalnızca Sahneleri Kur`.

## Kaynaklar ve açıklamalar

- **Görseller, efektler ve müzik:** bu oyun için kodla üretildi (`ArtSource/`, `Editor/Builders/`). Hazır oyun şablonu veya asset paketi kullanılmadı.
- **Yazı tipleri:** Oswald ve Inter, SIL Open Font License 1.1 (lisanslar `Assets/_Project/Fonts/` içinde).
- **Hiyeroglifler:** Windows'un Segoe UI Historic yazı tipinden görsele dönüştürüldü; yazı tipi dosyası projeyle dağıtılmaz.
- **Paketler:** Unity URP, Input System, TextMeshPro, Test Framework.
- **Yapay zekâ kullanımı:** kod, görseller ve sesler Claude (Anthropic) yardımıyla hazırlandı.
