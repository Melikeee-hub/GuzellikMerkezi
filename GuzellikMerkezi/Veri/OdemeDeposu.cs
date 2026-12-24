namespace GuzellikMerkezi
{
    public class OdemeDeposu : Depo<Odeme>
    {
        public override void Sil(long id) =>
            Veritabani.Calistir("DELETE FROM Odemeler WHERE OdemeId = $odeme", ("$odeme", id));

        protected override void Ekle(Odeme odeme) => Veritabani.Calistir(
            "INSERT INTO Odemeler (PaketId, Tutar, TaksitNo) VALUES ($paket, $tutar, $no)",
            ("$paket", odeme.PaketId), ("$tutar", (double)odeme.Tutar), ("$no", odeme.TaksitNo));
    }
}
