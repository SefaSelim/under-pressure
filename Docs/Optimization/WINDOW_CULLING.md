# Pencere culling'i (portal culling)

Branch `v0.30-window-culling`, 2026-11-29. Kod: `Assets/Scripts/Submarine/WindowCulling.cs`; sahnede `Render_WindowCulling`.

## Sorun
- Kabinin içinden dış dünya yalnızca baştaki camdan görünür. Unity buna rağmen kameranın görüş konisine giren her dış nesneyi çizer: arkadaki, yandaki ve gövdenin ardında kalan kayaları da.
- Dış dünyada 1851 MeshRenderer ve 887 kodla çizilen bitki öbeği var.
- Unity'nin hazır "baked occlusion" sistemi burada işe yaramaz: dünya her kare denizaltının etrafında hareket ediyor (`SubmarineDrive.ApplyWorldPose`), baked veri ise yalnızca hareketsiz nesneler için çalışır.

## Yöntem: tek hücreli, tek portallı görünürlük
Kabin bir "hücre", cam bir "portal" sayılır.

1. Her karede, kamera ve dünya yerleştikten sonra (`LateUpdate`, en geç sırada), gözden camın dört köşesine giden ışınlardan **dört yan düzlem** kurulur. Buna **camın düzlemi** eklenir; bu yalnızca camın önündekileri kabul eder.
   - Cam dikdörtgeni her yandan 0,3 m genişletilir. Bu pay çerçeveyi, camın dalgalı kırılmasını ve bir karelik gecikmeyi karşılar.
   - Bu beş düzlem, camdan görülebilecek uzayı tarif eden bir kesik piramittir (frustum). Resimlerdeki sarı çizgiler bunun yan kenarlarıdır.
2. Her dış nesnenin sınır kutusu bu piramitle test edilir (`GeometryUtility.TestPlanesAABB`).
   - Kutunun tamamı dışarıdaysa nesne çizilmez.
   - Ucu bile içeri giriyorsa çizilir. Kanyon tabanı ve büyük yan duvarlar tek parça dev mesh'ler olduğu için hep çizilir.
3. Çizilmeyen nesne `ShadowsOnly` moduna alınır: renk geçişinde çizilmez ama gölgesi kalır. Böylece görünen alanda hiçbir gölge kaybolmaz ve görüntü değişmez.
   - Zaten gölge atmayan nesneler tamamen kapatılır (`forceRenderingOff`).
   - Durum yalnızca değiştiği karede yazılır. Her karede 1851 nesneye dokunulmaz, sadece sınırı geçen birkaçına dokunulur.
4. Kodla çizilen bitki öbekleri (`ScatterField`) aynı testi bir küre ile sorar (`SeaLifeUtil.OutsideWindow`). Öbeğin yarıçapı bir kez, kendi yerleşimlerinden hesaplanır.

## Kendini kapattığı durumlar (her şey eski hâline döner)
- **Periskop:** periskobun ayrı bir kamerası yok; aynı kamera gövdenin dışına taşınır. Göz kabin kutusunun dışına çıktığında ya da oyuncunun görüşü periskoba bağlandığında culling durur.
- **Intro ve oyun sonu filmleri:** ana kameranın maskesi 0 olur ya da bir son oynar (`EndingRun.Any`).
- **Bileşen kapatıldığında.**

## Multiplayer
- Hiçbir şey ağdan gitmez: NetworkBehaviour, Command ya da SyncVar yok.
- Her oyuncunun bilgisayarı yalnızca kendi kamerası için karar verir. Biri periskoptayken diğeri kabinde culling'le oynamaya devam eder.
- Çarpışma kutuları, fizik ve sunucu mantığı etkilenmez; yalnızca çizim bayrakları değişir.

## Ölçümler (Editor, host)

| Göz nerede | Çizilmeyen dış nesne | Atlanan bitki öbeği |
|---|---|---|
| Ranzalar (arka) | 648–1367 / 1851 | 8–107 |
| Yan (sancak) | 601 / 1851 | 48 |
| Dümen (cama yakın) | 30–89 / 1851 | 10–61 |
| Periskop | 0 (kapalı) | 0 |

- **Aynı görüntü:** zaman dondurulmuş iki "açık" kare birbirinden ne kadar farklıysa, "açık" ile "kapalı" da o kadar farklı. Fark ekran greni ile camın dalgalanmasından geliyor.
- **Geçişte takılma yok:** periskoba girip çıkarken en kötü kare 12–29 ms, sabit hâlde 9–13 ms (Editor).
- Kare süresinin kesin kazancı Editor'da ölçülemedi; aynı durum 16 ms ile 1937 ms arasında ölçüldü. Kazanç renk geçişinde (ve derinlik/opak kopyada); gölge geçişi bilerek aynı bırakıldı.
- Denenmedi: iki oyuncu aynı anda, oyun derlemesi (build).

## Resimler
- `window_culling_topdown.png`:
  - A ve B aynı an (kapalı / açık);
  - C dümenden;
  - D periskop.

  C ve D koşunun ilerleyen bir anından; kanyonun o bölümü farklı.
- `window_culling_cabin_same.png`: kabinden aynı görüntü, açık / kapalı.
