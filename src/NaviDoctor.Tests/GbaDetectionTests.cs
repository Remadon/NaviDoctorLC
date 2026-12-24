using System;
using NaviDoctor.gba;
using NaviDoctor.models;

namespace NaviDoctor.Tests
{
    public static class GbaDetectionTests
    {
        public static void RunAll()
        {
            Check.Section("Telling GBA saves apart");
            Check.Run("a BN4 save is recognised and opened", () =>
            {
                var d = GbaSaves.Detect(Bn4Fixture.Build());
                Check.True(d.IsGbaSized, "right size");
                Check.True(d.Family == GbaFamilies.BN4, "BN4");
                Check.True(d.Bn4 != null && d.CanEdit, "opened and editable");
            });
            Check.Run("a BN1 save is recognised but cannot be edited yet", () =>
            {
                var d = GbaSaves.Detect(Bn4Fixture.BuildBn1());
                Check.True(d.Family == GbaFamilies.BN1, "BN1");
                Check.True(!d.CanEdit, "not editable");
                Check.True(d.Message.Contains("not supported yet"), "says so");
            });
            Check.Run("a padded 128 KiB BN4 save is recognised too", () =>
            {
                var d = GbaSaves.Detect(Bn4Fixture.Build(padded: true));
                Check.True(d.Family == GbaFamilies.BN4 && d.Bn4 != null, "BN4");
            });
            Check.Run("a 32 KiB file nobody recognises says what is supported", () =>
            {
                var d = GbaSaves.Detect(new byte[GbaSaves.SaveSize]);
                Check.True(d.IsGbaSized && d.Family == null, "GBA sized, no game");
                Check.True(d.Message.Contains("Battle Network 4"), "names what works");
            });
            Check.Run("Legacy Collection sized files and nonsense are not GBA saves", () =>
            {
                foreach (int size in new[] { 0, 8909, 14976, 32767, 32769, 65536 })
                    Check.True(!GbaSaves.Detect(new byte[size]).IsGbaSized, "size " + size);
                Check.True(!GbaSaves.Detect(null).IsGbaSized, "null");
            });

            Check.Section("Game registry");
            Check.Run("every game in GameTitle is claimed by exactly one family", () =>
            {
                foreach (GameTitle.Title title in Enum.GetValues(typeof(GameTitle.Title)))
                {
                    int claims = 0;
                    foreach (var f in GbaFamilies.All)
                        foreach (var v in f.Versions) if (v == title) claims++;
                    Check.Equal(1, claims, title + " is claimed by");
                }
            });
            Check.Run("games that came in two versions list both", () =>
            {
                Check.Equal(1, GbaFamilies.BN1.Versions.Length, "BN1");
                Check.Equal(1, GbaFamilies.BN2.Versions.Length, "BN2");
                foreach (var f in new[] { GbaFamilies.BN3, GbaFamilies.BN4, GbaFamilies.BN5, GbaFamilies.BN6 })
                    Check.Equal(2, f.Versions.Length, f.Name);
            });
            Check.Run("the support levels are what the roadmap says (change them on purpose, with the roadmap)", () =>
            {
                Check.True(GbaFamilies.BN1.Support == GbaSupport.Recognized, "BN1 recognised");
                Check.True(GbaFamilies.BN2.Support == GbaSupport.Planned, "BN2 planned");
                Check.True(GbaFamilies.BN3.Support == GbaSupport.Planned, "BN3 planned");
                Check.True(GbaFamilies.BN4.Support == GbaSupport.Editable, "BN4 editable");
                Check.True(GbaFamilies.BN5.Support == GbaSupport.Planned, "BN5 planned");
                Check.True(GbaFamilies.BN6.Support == GbaSupport.Planned, "BN6 planned");
            });
        }
    }
}
