using System.Drawing;

namespace iFOUND.UI
{
    // Same names and values as the design tokens in docs/design/TEMPLATE.dc.html
    public class Palette
    {
        public bool IsDark;

        public Color Bg, Surface, Surface2, Ink, Ink2, Line, Ctl, Ph;
        public Color Nav, NavInk, NavInk2, NavLine, NavEdge;
        public Color Pri, PriInk, PriSoft, Link;
        public Color Ok, OkInk, OkSoft, OkText, OkBg;
        public Color Bad, BadInk, BadBg, Warn;
        public Color Sel, SelLine, Photo, InputBg;
        public Color ChipOn, ChipOnInk, ChipOnLine, Scrim;
        public Color OfficeInk, OfficeBg, ReviewInk, ReviewBg, ReadyInk, ReadyBg;
        public Color DoneInk, DoneBg, NotInInk, NotInBg, BadTagInk, BadTagBg, ExpiredInk, ExpiredBg;
        // Sign-in hero and the two-color "iFOUND" word mark
        public Color HeroBg, HeroPhoto, HeroPhotoInk, HeroBadge, BrandI, BrandFound;

        public static readonly Color Yellow = Hex("#FFF200");
        public static readonly Color YellowInk = Hex("#191A1F");

        public static Palette CreateLight()
        {
            Palette p = new Palette();
            p.IsDark = false;
            p.Bg = Hex("#F3F5F8"); p.Surface = Hex("#FFFFFF"); p.Surface2 = Hex("#F1F4F7");
            p.Ink = Hex("#191A1F"); p.Ink2 = Hex("#595D69"); p.Line = Hex("#D9DEE4"); p.Ctl = Hex("#8A94A3"); p.Ph = Hex("#6B7280");
            p.Nav = Hex("#0070BC"); p.NavInk = Hex("#FFFFFF"); p.NavInk2 = Hex("#F0F7FC"); p.NavLine = Hex("#0B5E9E"); p.NavEdge = Hex("#0070BC");
            p.Pri = Hex("#0070BC"); p.PriInk = Hex("#FFFFFF"); p.PriSoft = Color.FromArgb(41, 255, 255, 255); p.Link = Hex("#005A99");
            p.Ok = Hex("#0E7A55"); p.OkInk = Hex("#FFFFFF"); p.OkSoft = Color.FromArgb(41, 255, 255, 255); p.OkText = Hex("#0B6E4F"); p.OkBg = Hex("#DDF3EA");
            p.Bad = Hex("#B3261E"); p.BadInk = Hex("#FFFFFF"); p.BadBg = Hex("#FBE5E7"); p.Warn = Hex("#8A6A00");
            p.Sel = Hex("#EAF4FC"); p.SelLine = Hex("#0070BC"); p.Photo = Hex("#E4E8ED"); p.InputBg = Hex("#FFFFFF");
            p.ChipOn = Hex("#191A1F"); p.ChipOnInk = Hex("#FFFFFF"); p.ChipOnLine = Hex("#191A1F"); p.Scrim = Color.FromArgb(140, 16, 24, 40);
            p.OfficeInk = Hex("#005A99"); p.OfficeBg = Hex("#E1EFFA");
            p.ReviewInk = Hex("#6B5300"); p.ReviewBg = Hex("#FFF6B3");
            p.ReadyInk = Hex("#0B6E4F"); p.ReadyBg = Hex("#DDF3EA");
            p.DoneInk = Hex("#595D69"); p.DoneBg = Hex("#ECEEF1");
            p.NotInInk = Hex("#5E3A96"); p.NotInBg = Hex("#F0E8FA");
            p.BadTagInk = Hex("#A1262F"); p.BadTagBg = Hex("#FBE5E7");
            p.ExpiredInk = Hex("#8A4B00"); p.ExpiredBg = Hex("#FDEBD8");
            p.HeroBg = Hex("#FFFFFF"); p.HeroPhoto = Hex("#CFE3F3"); p.HeroPhotoInk = Hex("#0B4F86"); p.HeroBadge = Hex("#FCFEFF");
            p.BrandI = Hex("#0070BC"); p.BrandFound = Hex("#0070BC");
            return p;
        }

        public static Palette CreateDark()
        {
            Palette p = new Palette();
            p.IsDark = true;
            p.Bg = Hex("#0A1624"); p.Surface = Hex("#0F2133"); p.Surface2 = Hex("#132A40");
            p.Ink = Hex("#EDF2F7"); p.Ink2 = Hex("#A3B3C4"); p.Line = Hex("#2A4560"); p.Ctl = Hex("#4A6E92"); p.Ph = Hex("#8FA3B8");
            p.Nav = Hex("#071120"); p.NavInk = Hex("#EDF2F7"); p.NavInk2 = Hex("#C5D2DF"); p.NavLine = Hex("#1A2E44"); p.NavEdge = Hex("#1A2E44");
            p.Pri = Hex("#4DA3E8"); p.PriInk = Hex("#06121F"); p.PriSoft = Color.FromArgb(36, 6, 18, 31); p.Link = Hex("#7CC0F5");
            p.Ok = Hex("#3CC48E"); p.OkInk = Hex("#06121F"); p.OkSoft = Color.FromArgb(36, 6, 18, 31); p.OkText = Hex("#6FDCB3"); p.OkBg = Hex("#0F3A2E");
            p.Bad = Hex("#FF8A80"); p.BadInk = Hex("#2A0D0D"); p.BadBg = Hex("#3E1A20"); p.Warn = Hex("#FFF200");
            p.Sel = Hex("#16304A"); p.SelLine = Hex("#4DA3E8"); p.Photo = Hex("#1A3049"); p.InputBg = Hex("#0B1B2B");
            p.ChipOn = Hex("#12314E"); p.ChipOnInk = Hex("#EDF2F7"); p.ChipOnLine = Hex("#4DA3E8"); p.Scrim = Color.FromArgb(158, 0, 0, 0);
            p.OfficeInk = Hex("#8CC8F5"); p.OfficeBg = Hex("#12314E");
            p.ReviewInk = Hex("#FFF200"); p.ReviewBg = Hex("#3A3510");
            p.ReadyInk = Hex("#6FDCB3"); p.ReadyBg = Hex("#0F3A2E");
            p.DoneInk = Hex("#A3B3C4"); p.DoneBg = Hex("#1B2B3D");
            p.NotInInk = Hex("#CBB2F0"); p.NotInBg = Hex("#2B2140");
            p.BadTagInk = Hex("#FF9AA2"); p.BadTagBg = Hex("#3E1A20");
            p.ExpiredInk = Hex("#FFC58A"); p.ExpiredBg = Hex("#3A2610");
            p.HeroBg = Hex("#071120"); p.HeroPhoto = Hex("#12314E"); p.HeroPhotoInk = Hex("#8CC8F5"); p.HeroBadge = Hex("#081525");
            p.BrandI = Hex("#FFF200"); p.BrandFound = Hex("#FFFFFF");
            return p;
        }

        public Color Get(ColorRole role)
        {
            switch (role)
            {
                case ColorRole.Bg: return Bg;
                case ColorRole.Surface: return Surface;
                case ColorRole.Surface2: return Surface2;
                case ColorRole.Ink: return Ink;
                case ColorRole.Ink2: return Ink2;
                case ColorRole.Line: return Line;
                case ColorRole.Ctl: return Ctl;
                case ColorRole.Placeholder: return Ph;
                case ColorRole.Nav: return Nav;
                case ColorRole.NavInk: return NavInk;
                case ColorRole.NavInk2: return NavInk2;
                case ColorRole.NavLine: return NavLine;
                case ColorRole.NavEdge: return NavEdge;
                case ColorRole.Pri: return Pri;
                case ColorRole.PriInk: return PriInk;
                case ColorRole.PriSoft: return PriSoft;
                case ColorRole.Link: return Link;
                case ColorRole.Ok: return Ok;
                case ColorRole.OkInk: return OkInk;
                case ColorRole.OkSoft: return OkSoft;
                case ColorRole.OkText: return OkText;
                case ColorRole.OkBg: return OkBg;
                case ColorRole.Bad: return Bad;
                case ColorRole.BadInk: return BadInk;
                case ColorRole.BadBg: return BadBg;
                case ColorRole.Warn: return Warn;
                case ColorRole.Sel: return Sel;
                case ColorRole.SelLine: return SelLine;
                case ColorRole.Photo: return Photo;
                case ColorRole.InputBg: return InputBg;
                case ColorRole.ChipOn: return ChipOn;
                case ColorRole.ChipOnInk: return ChipOnInk;
                case ColorRole.ChipOnLine: return ChipOnLine;
                case ColorRole.Yellow: return Yellow;
                case ColorRole.YellowInk: return YellowInk;
                case ColorRole.White: return Color.White;
                case ColorRole.Black: return Color.Black;
                case ColorRole.StiBlue: return Hex("#0070BC");
                case ColorRole.OfficeInk: return OfficeInk;
                case ColorRole.OfficeBg: return OfficeBg;
                case ColorRole.ReviewInk: return ReviewInk;
                case ColorRole.ReviewBg: return ReviewBg;
                case ColorRole.ReadyInk: return ReadyInk;
                case ColorRole.ReadyBg: return ReadyBg;
                case ColorRole.DoneInk: return DoneInk;
                case ColorRole.DoneBg: return DoneBg;
                case ColorRole.NotInInk: return NotInInk;
                case ColorRole.NotInBg: return NotInBg;
                case ColorRole.BadTagInk: return BadTagInk;
                case ColorRole.BadTagBg: return BadTagBg;
                case ColorRole.ExpiredInk: return ExpiredInk;
                case ColorRole.ExpiredBg: return ExpiredBg;
                case ColorRole.HeroBg: return HeroBg;
                case ColorRole.HeroPhoto: return HeroPhoto;
                case ColorRole.HeroPhotoInk: return HeroPhotoInk;
                case ColorRole.HeroBadge: return HeroBadge;
                case ColorRole.BrandI: return BrandI;
                case ColorRole.BrandFound: return BrandFound;
                default: return Color.Transparent;
            }
        }

        public static Color Hex(string hex)
        {
            return ColorTranslator.FromHtml(hex);
        }

        // Paints a see-through color (like rgba in CSS) over a solid background
        public static Color Blend(Color top, Color bottom)
        {
            float a = top.A / 255f;
            return Color.FromArgb(
                (int)(top.R * a + bottom.R * (1 - a)),
                (int)(top.G * a + bottom.G * (1 - a)),
                (int)(top.B * a + bottom.B * (1 - a)));
        }
    }
}
