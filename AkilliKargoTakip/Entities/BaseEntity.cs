using System.ComponentModel;

namespace AkilliKargoTakip.Entities
{
    /// <summary>
    /// Tüm veritabanı varlık sınıflarının türediği soyut temel sınıf.
    /// Ortak kimlik ve tarih alanlarını barındırır.
    /// </summary>
    public abstract class BaseEntity
    {
        /// <summary>
        /// Kaydın benzersiz birincil anahtar değeri.
        /// </summary>
        [DisplayName("ID")]
        public int Id { get; set; }

        /// <summary>
        /// Kaydın oluşturulma tarih ve saati.
        /// </summary>
        [DisplayName("Oluşturma Tarihi")]
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        /// <summary>
        /// Kaydın en son güncellendiği tarih ve saat.
        /// </summary>
        [DisplayName("Güncelleme Tarihi")]
        public DateTime? GuncellemeTarihi { get; set; }
    }
}
