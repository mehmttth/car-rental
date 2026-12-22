using System;
using System.Collections.Generic;
using Npgsql;
using NpgsqlTypes;

namespace arackiralamaotomasyonu
{
    internal sealed partial class PostgresDatabase
    {
        internal T WithLogin<T>(string epostaAdresi, Func<Member, Writer, T> eylem)
        {
            using (var baglanti = Open())
            using (var islemBlogu = baglanti.BeginTransaction())
            {
                LockWrites(baglanti, islemBlogu);
                Member uye;
                using (var komut = new NpgsqlCommand(@"SELECT id, ad_soyad, eposta, telefon, dogum_tarihi, ehliyet_tarihi,
                    parola_tuzu, parola_ozeti, rol, askida, hatali_giris, kilit_bitis, sifirlama_ozeti, sifirlama_bitis, ofis_id
                    FROM driveflow.uyeler WHERE eposta_anahtari = @email FOR UPDATE", baglanti, islemBlogu))
                {
                    komut.Parameters.AddWithValue("email", epostaAdresi.Trim().ToUpperInvariant());
                    using (var satir = komut.ExecuteReader()) uye = satir.Read() ? ReadMember(satir) : null;
                }
                var sonuc = eylem(uye, new Writer(baglanti, islemBlogu));
                islemBlogu.Commit();
                return sonuc;
            }
        }

        internal byte[] GetPhoto(Guid kimlik)
        {
            using (var baglanti = Open())
            using (var komut = new NpgsqlCommand("SELECT fotograf FROM driveflow.araclar WHERE id=@id", baglanti))
            {
                komut.Parameters.AddWithValue("id", kimlik);
                return komut.ExecuteScalar() as byte[];
            }
        }

        internal byte[] GetMemberPhoto(Guid kimlik)
        {
            using (var baglanti = Open())
            using (var komut = new NpgsqlCommand("SELECT profil_fotografi FROM driveflow.uyeler WHERE id=@id", baglanti))
            {
                komut.Parameters.AddWithValue("id", kimlik);
                return komut.ExecuteScalar() as byte[];
            }
        }

        internal T ReadRelated<T>(Func<RentalData, Writer, T> oku)
        {
            using (var baglanti = Open())
            using (var islemBlogu = baglanti.BeginTransaction(System.Data.IsolationLevel.RepeatableRead))
            {
                var sonuc = oku(Load(baglanti, islemBlogu), new Writer(baglanti, islemBlogu));
                islemBlogu.Commit();
                return sonuc;
            }
        }

        internal sealed partial class Writer
        {
            private void Change(string sql, params NpgsqlParameter[] parametreler)
            {
                using (var kmt = new NpgsqlCommand(sql, baglanti, islemBlogu))
                {
                    kmt.Parameters.AddRange(parametreler);
                    Execute(kmt);
                }
            }

            private static NpgsqlParameter Param(string anahtar, NpgsqlDbType tur, object value)
                => new NpgsqlParameter(anahtar, tur) { Value = value ?? DBNull.Value };
            private static NpgsqlParameter Id(Guid kimlik) => Param("id", NpgsqlDbType.Uuid, kimlik);
            private static NpgsqlParameter Text(string anahtar, string value) => Param(anahtar, NpgsqlDbType.Text, value);
            private static NpgsqlParameter Number(string anahtar, decimal value) => Param(anahtar, NpgsqlDbType.Numeric, value);
            private static NpgsqlParameter Status(string anahtar, short value) => Param(anahtar, NpgsqlDbType.Smallint, value);
            private static NpgsqlParameter Time(DateTime? value) => Param("time", NpgsqlDbType.TimestampTz, value?.ToUniversalTime());

            internal void SetLoginState(Guid kimlik, int sayi, DateTime? sonaKadar)
                => Change("UPDATE driveflow.uyeler SET hatali_giris=@count,kilit_bitis=@time WHERE id=@id",
                    Id(kimlik), Param("count", NpgsqlDbType.Integer, sayi), Time(sonaKadar));

            internal void SetReset(Guid kimlik, string ozetDegeri, DateTime bitisZamani)
                => Change("UPDATE driveflow.uyeler SET sifirlama_ozeti=@hash,sifirlama_bitis=@time WHERE id=@id",
                    Id(kimlik), Text("hash", ozetDegeri), Time(bitisZamani));

            internal void SavePassword(Guid kimlik, string tuz, string ozetDegeri)
                => Change(@"UPDATE driveflow.uyeler SET parola_tuzu=@salt,parola_ozeti=@hash,hatali_giris=0,
                    kilit_bitis=NULL,sifirlama_ozeti=NULL,sifirlama_bitis=NULL WHERE id=@id",
                    Id(kimlik), Text("salt", tuz), Text("hash", ozetDegeri));

            internal void SaveEmail(Guid kimlik, string eposta)
                => Change("UPDATE driveflow.uyeler SET eposta=@email, eposta_anahtari=@key WHERE id=@id",
                    Id(kimlik), Text("email", eposta), Text("key", eposta.ToUpperInvariant()));

            internal void SavePhone(Guid kimlik, string telefonNo)
                => Change("UPDATE driveflow.uyeler SET telefon=@phone WHERE id=@id", Id(kimlik), Text("phone", telefonNo));

            internal void SaveMemberPhoto(Guid kimlik, byte[] baytlar)
                => Change("UPDATE driveflow.uyeler SET profil_fotografi=@photo WHERE id=@id", Id(kimlik),
                    Param("photo", NpgsqlDbType.Bytea, (object)baytlar ?? DBNull.Value));

            internal void SavePhoto(Guid kimlik, byte[] baytlar)
                => Change("UPDATE driveflow.araclar SET fotograf=@photo WHERE id=@id", Id(kimlik), Param("photo", NpgsqlDbType.Bytea, baytlar));

            /// <summary>Ofisi ekler ya da günceller; kaydın kimliğini döner.</summary>
            internal long SaveOffice(Office ofis, string eskiAd)
            {
                var ad = Text("name", ofis.Name);
                var adres = Text("address", ofis.Address);
                var telefon = Text("phone", ofis.Phone);
                var saatler = Text("hours", ofis.Hours);
                if (eskiAd == null)
                {
                    using (var komut = new NpgsqlCommand(@"INSERT INTO driveflow.ofisler(ad, adres, telefon, saatler)
                        VALUES (@name, @address, @phone, @hours) RETURNING id", baglanti, islemBlogu))
                    {
                        komut.Parameters.AddRange(new[] { ad, adres, telefon, saatler });
                        return (long)komut.ExecuteScalar();
                    }
                }

                Change(@"UPDATE driveflow.ofisler SET ad=@name, adres=@address, telefon=@phone, saatler=@hours, aktif=true WHERE id=@id",
                    ad, adres, telefon, saatler, Param("id", NpgsqlDbType.Bigint, ofis.Id));
                if (eskiAd == ofis.Name) return ofis.Id;
                using (var komut = new NpgsqlCommand(@"UPDATE driveflow.kiralamalar SET sube=@name
                    WHERE sube=@previous AND durum IN (0, 1, 2)", baglanti, islemBlogu))
                {
                    komut.Parameters.Add(Text("name", ofis.Name));
                    komut.Parameters.Add(Text("previous", eskiAd));
                    komut.ExecuteNonQuery();
                }
                return ofis.Id;
            }

            internal void DeactivateOffice(long ofisKimligi)
                => Change("UPDATE driveflow.ofisler SET aktif=false WHERE id=@id",
                    Param("id", NpgsqlDbType.Bigint, ofisKimligi));

            internal void SaveWeekendDiscount(Rental kiralama)
                => Change("UPDATE driveflow.kiralamalar SET hafta_sonu_indirim_yuzdesi=@discount WHERE id=@id",
                    Id(kiralama.Id), Status("discount", kiralama.WeekendDiscountPercent));

            internal void SaveMonthlyRates(Vehicle arac)
                => Change(@"UPDATE driveflow.araclar SET aylik_1_2=@short, aylik_3_4=@medium, aylik_5_6=@long WHERE id=@id",
                    Id(arac.Id), Param("short", NpgsqlDbType.Numeric, arac.MonthlyRate1To2),
                    Param("medium", NpgsqlDbType.Numeric, arac.MonthlyRate3To4), Param("long", NpgsqlDbType.Numeric, arac.MonthlyRate5To6));

            internal void SaveDates(Rental kiralama)
                => Change("UPDATE driveflow.kiralamalar SET alis_tarihi=@start,iade_tarihi=@end,paket_ay=@months WHERE id=@id",
                    Id(kiralama.Id), Param("start", NpgsqlDbType.Date, kiralama.Start.Date), Param("end", NpgsqlDbType.Date, kiralama.End.Date),
                    Status("months", kiralama.PackageMonths));

            internal void SaveBilling(Rental r)
                => Change(@"UPDATE driveflow.kiralamalar SET gecikme_ucreti=@late,odeme_durumu=@payment,tahsilat=@total,
                    depozito=@deposit,depozito_durumu=@deposit_state WHERE id=@id",
                    Id(r.Id), Number("late", r.LateFee), Status("payment", (short)r.Payment), Number("total", r.Collected),
                    Number("deposit", r.Deposit), Status("deposit_state", (short)r.DepositState));

            internal void RentalEvent(Guid kiralama, Guid islemYapan, string eylem, string gerekceMetni)
                => Change("INSERT INTO driveflow.kiralama_gecmisi(kiralama_id,uye_id,islem,gerekce) VALUES(@id,@actor,@action,@reason)",
                    Id(kiralama), Param("actor", NpgsqlDbType.Uuid, islemYapan), Text("action", eylem), Text("reason", gerekceMetni));

            internal void MaintenanceEvent(Guid aracKaydi, Guid islemYapan, FleetStatus hal, string gerekceMetni)
                => Change("INSERT INTO driveflow.bakim_gecmisi(arac_id,gorevli_id,durum,gerekce) VALUES(@id,@actor,@state,@reason)",
                    Id(aracKaydi), Param("actor", NpgsqlDbType.Uuid, islemYapan), Status("state", (short)hal), Text("reason", gerekceMetni));

            internal void InsertInspection(Guid kiralama, Guid islemYapan, bool iadeMi, VehicleInspection kontrolKaydi)
                => Change(@"INSERT INTO driveflow.arac_kontrolleri(kiralama_id,iade,kilometre,yakit,hasar,notlar,gorevli_id)
                    VALUES(@id,@returning,@km,@fuel,@damage,@note,@actor)",
                    Id(kiralama), Param("returning", NpgsqlDbType.Boolean, iadeMi), Param("km", NpgsqlDbType.Integer, kontrolKaydi.Odometer),
                    Status("fuel", (short)kontrolKaydi.Fuel), Text("damage", kontrolKaydi.Damage), Text("note", kontrolKaydi.Note),
                    Param("actor", NpgsqlDbType.Uuid, islemYapan));

            internal List<VehicleInspection> ReadInspections(Guid kimlik)
            {
                const string sql = @"SELECT k.iade,k.kilometre,k.yakit,k.hasar,k.notlar,k.tarih,u.ad_soyad
                    FROM driveflow.arac_kontrolleri k JOIN driveflow.uyeler u ON k.gorevli_id=u.id WHERE k.kiralama_id=@id ORDER BY k.iade";
                var sonuc = new List<VehicleInspection>();
                using (var kmt = new NpgsqlCommand(sql, baglanti, islemBlogu))
                {
                    kmt.Parameters.Add(Id(kimlik));
                    using (var satir = kmt.ExecuteReader())
                        while (satir.Read()) sonuc.Add(new VehicleInspection
                        {
                            Returning = satir.GetBoolean(0), Odometer = satir.GetInt32(1), Fuel = satir.GetInt16(2), Damage = satir.GetString(3),
                            Note = satir.GetString(4), At = satir.GetDateTime(5).ToLocalTime(), Operator = satir.GetString(6)
                        });
                }
                return sonuc;
            }

            internal List<OperationEvent> ReadEvents(Guid kimlik, bool bakim)
            {
                string sql = bakim
                    ? @"SELECT b.tarih,u.ad_soyad,b.durum,b.gerekce FROM driveflow.bakim_gecmisi b
                        JOIN driveflow.uyeler u ON b.gorevli_id=u.id WHERE b.arac_id=@id ORDER BY b.sira DESC"
                    : @"SELECT k.tarih,coalesce(u.ad_soyad,'—'),k.islem,k.gerekce FROM driveflow.kiralama_gecmisi k
                        LEFT JOIN driveflow.uyeler u ON k.uye_id=u.id WHERE k.kiralama_id=@id ORDER BY k.sira DESC";
                var sonuc = new List<OperationEvent>();
                using (var kmt = new NpgsqlCommand(sql, baglanti, islemBlogu))
                {
                    kmt.Parameters.Add(Id(kimlik));
                    using (var satir = kmt.ExecuteReader())
                        while (satir.Read()) sonuc.Add(new OperationEvent
                        {
                            At = satir.GetDateTime(0).ToLocalTime(), Operator = satir.GetString(1),
                            Action = bakim ? FormTools.FleetLabel((FleetStatus)satir.GetInt16(2)) : satir.GetString(2),
                            Note = satir.GetString(3)
                        });
                }
                return sonuc;
            }
        }
    }
}
