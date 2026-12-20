# FonTrack

ASP.NET Core MVC (.NET 10) ve Entity Framework Core ile hazırlanmış yerel fon takip uygulaması. Proje, daha önce kurduğunuz MySQL `fontrack` veritabanını ve TEFAS fiyatlarını kullanır. Bu pakette SQL dosyası, veritabanı yedeği, parola veya hazır kullanıcı hesabı yoktur. Uygulama açılışta veritabanı oluşturmaz veya şemayı değiştirmez.

## Mac'te çalıştırma

1. Eski uygulama açıksa terminalinde **Control + C** ile durdurun. Yeni ZIP'i ayrı bir klasöre çıkarın. VS Code'da `FonTrack.sln` dosyasının bulunduğu klasörü açın.
2. MySQL çalışırken VS Code terminalinde şu komutları çalıştırın.

```bash
cd FonTrack.Web
dotnet run --launch-profile https
```

3. [Giriş yap](https://localhost:7275/Account/Login) sayfasını açın. Mevcut e-posta ve parolanızı kullanın. [Kayıt ol](https://localhost:7275/Account/Register) ekranından yeni bir test hesabı da açabilirsiniz.

Önceki tam paketle aynı User Secrets kimliği kullanılır. Bağlantı ayarını bulamazsa `FonTrack.Web` içindeyken `python3 baglanti.py` çalıştırıp yerel MySQL kullanıcı adını, portu ve MySQL parolasını girin. Ayar proje dışında .NET User Secrets deposunda saklanır. Bu yerel depo şifrelenmez. Uygulamayı HTTPS profiliyle yeniden başlatın.

## Üç rolle deneme

**Yatırımcı (User)**  
Yeni kayıtlar otomatik olarak yatırımcı olur. **Panelim** sayfasında portföy oluşturun. **İşlemler →** ile açın. Örneğin AAV fonundan 01.12.2026 tarihli 100 pay alın. Sonra 08.12.2026 tarihli 40 pay satın. 60 pay kalır. İşlem geçmişini ve kâr-zarar tutarlarını aynı sayfada görebilirsiniz. Adı değiştirilebilen portföylerin yalnızca boş olanları silinebilir. Denemeler de yerel veritabanınıza kaydedilir.

**Sistem yöneticisi (Admin)**  
Zaten bir Admin varsa o hesapla giriş yapın. İlk Admin için ayrı bir test hesabı kaydedin. Uygulamayı **Control + C** ile durdurun. Aşağıdaki örnek e-postanın yerine kayıtlı yönetici hesabınızın e-postasını yazın.

```bash
dotnet run --launch-profile https -- --ilk-admin admin@example.org
dotnet run --launch-profile https
```

Bu komut yalnızca Development ortamında, henüz bir Admin yoksa çalışır. Tekrar giriş yapın. **Panelim → Kullanıcı yönetimi** altında başka bir hesabı **Fon yöneticisi** olarak kaydedin. **Fon atamaya dön** bağlantısıyla bir fon ve yönetici seçip **Ata** düğmesine basın. Rol değiştiğinde ilgili kullanıcı yeniden giriş yapmalıdır.

**Fon yöneticisi (FundManager)**  
**Panelim** sayfasında atanmış bir fon seçin. Son kayıtlı fiyat AJAX ile görünür. Yeni bir fiyat kaydetmek için o fonun henüz fiyatı olmayan bir tarihi ve pozitif birim fiyatı girin. Kayıtlar kalıcıdır. Gerçek TEFAS verilerinizi korumak için deneme fiyatlarını yalnızca bir test veritabanında kullanın.

## Hesaplama ve kapsam

- Fiyatlar daha önce aktarılan tarihsel TEFAS kayıtlarından veya fon yöneticisinin girişlerinden gelir. Canlı veri akışı ve gerçek emir iletimi yoktur.
- İşlemler seçilen tarihe ve aynı gün içinde kayıt sırasına göre hesaplanır. Geçmiş bir işlem sonraki bir satışı geçersiz kılacaksa uygulama işlemi reddeder.
- Alışlar ağırlıklı ortalama maliyete eklenir. Satış kârı veya zararı, satılan payların tutarı ile maliyeti arasındaki farktır. Açık kâr veya zarar, kalan payların son kayıtlı fiyatla değeri ile kalan maliyet arasındaki farktır. Toplam bu iki tutarın toplamıdır. Hesaplanan tutarlar ekranda kuruşa yuvarlanır. Ayrı gösterilen değerlerin toplamında bir kuruş fark oluşabilir.
- Portföy değeri yalnızca eldeki fonları kapsar. Satış nakdi, komisyon ve vergi hesaba katılmaz.
- MVC kaynakları `FonTrack.Web` altındadır. `Data` ve `Models/Entities` mevcut şemadan EF Core Database First ile üretilmiştir. Yeniden scaffold veya migration çalıştırmak gerekmez.
