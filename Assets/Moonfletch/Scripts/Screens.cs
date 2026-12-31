using System;
using System.Collections.Generic;
using System.Linq;
using Moonfletch.Core;
using UnityEngine;
using UnityEngine.UI;

/// Every screen of the game. A page is built when it opens and thrown away when it closes.
public class Screens
{
    readonly Ui ui = new();
    readonly Game game;
    readonly Image curtain;

    RectTransform page, hud, over, wind;
    Action back;
    Text score, arrows, windText, say, sub, clock, goal, special, hint;
    Image cross, bossBar;
    Image[] ring, quiver, hearts;
    float said, hinted, flash;
    int place;
    bool sure, retold, onPad;
    string open;

    static Profile Me => Save.Me;

    public Screens(Game game)
    {
        this.game = game;
        curtain = ui.Cover(ui.Root, Ui.Ink);
        curtain.gameObject.SetActive(false);
        ui.Root.gameObject.AddComponent<Ticker>().tick = Tick;
    }

    void Tick()
    {
        if (curtain.gameObject.activeSelf) curtain.transform.SetAsLastSibling();
        if (!hud) return;
        said -= Time.deltaTime;
        float a = Mathf.Clamp01(said * 2.5f);
        say.transform.parent.gameObject.SetActive(a > 0f);
        say.transform.parent.localScale = Vector3.one * (1f + Mathf.Max(0f, said - 1.35f) * 0.6f);
        flash = Mathf.MoveTowards(flash, 0f, Time.deltaTime * 3.5f);
        if ((hinted -= Time.deltaTime) <= 0f && hint) { UnityEngine.Object.Destroy(hint.transform.parent.gameObject); hint = null; }
    }

    public void Curtain(bool on) => curtain.gameObject.SetActive(on);
    public void Back() => back?.Invoke();

    /// A sheet written again, with another place or another answer in it, does not come in again.
    RectTransform Open(string name, Action goBack)
    {
        bool again = open == name;
        open = name;
        back = goBack;
        if (over) UnityEngine.Object.Destroy(over.gameObject);
        // in a pause the sheet goes over the stage, which is still there
        bool waiting = Time.timeScale <= 0f;
        if (!waiting && page) UnityEngine.Object.Destroy(page.gameObject);
        var p = ui.Screen(name);
        if (waiting) over = p; else page = p;
        p.gameObject.AddComponent<CanvasGroup>();
        if (!again) p.gameObject.AddComponent<PageIn>();
        return p;
    }

    static void Focus(RectTransform screen, Leaf first)
    {
        screen.gameObject.AddComponent<MenuFocus>().first = first.gameObject;
        Ui.Focus(first.gameObject);
    }

    /// A sheet of the almanac, with its title and what you own.
    RectTransform Sheet(string title, Action goBack, out Leaf bye)
    {
        var p = Open(title, goBack);
        var s = ui.Panel(p, Ui.Middle, Vector2.zero, new Vector2(1720f, 980f));
        ui.Label(s, title, 62, Ui.Top, new Vector2(0f, 40f), new Vector2(1000f, 80f), Ui.Ink, TextAnchor.MiddleCenter, true);
        ui.Ornament(s, new Vector2(0f, 118f));
        Purse(s, new Vector2(-70f, 56f));
        bye = ui.Button(s, "Back", new Vector2(70f, 56f), new Vector2(210f, 62f), goBack, 28);
        return s;
    }

    void Purse(Transform s, Vector2 at)
    {
        var b = ui.Box(s, Ui.TopRight, at, new Vector2(380f, 60f));
        ui.Moons(b, Ui.TopLeft, new Vector2(0f, 9f), 1, 40f, 1);
        ui.Label(b, Me.Moons + " / 120", 34, Ui.TopLeft, new Vector2(52f, 6f), new Vector2(140f, 48f), Ui.Ink);
        ui.Label(b, L.F("{0} silver", Me.silver), 34, Ui.TopRight, new Vector2(0f, 6f), new Vector2(190f, 48f), Ui.Ink, TextAnchor.MiddleRight);
    }

    // ---- menu ---------------------------------------------------------------------------------------

    public void Title()
    {
        if (hud) UnityEngine.Object.Destroy(hud.gameObject);
        hud = null;
        sure = false;
        var p = Open("Title", null);
        var s = ui.Panel(p, new Vector2(0f, 0.5f), new Vector2(90f, 0f), new Vector2(620f, 960f));
        ui.Label(s, "MOONFLETCH", 72, Ui.Top, new Vector2(0f, 48f), new Vector2(540f, 90f), Ui.Ink, TextAnchor.MiddleCenter, true);
        ui.Ornament(s, new Vector2(0f, 142f), 380f);
        ui.Label(s, "Read the wind. Loose by moonlight.", 30, Ui.Top, new Vector2(0f, 184f), new Vector2(540f, 44f), Ui.Faded, TextAnchor.MiddleCenter, false, true);
        float y = 246f;
        Leaf Add(string text, Action go) { var b = ui.Button(s, text, new Vector2(60f, y), new Vector2(500f, 66f), go, 32); y += 72f; return b; }
        var first = Add(Me.Moons > 0 ? "Continue" : "Play", Campaign);
        Add("Cups", Cups);
        Add("The Long Watch", LongWatch);
        Add("Stage of the day", Daily);
        Add("Bows and arrows", () => Shop(0));
        Add("Trophies", Trophies);
        Add("Options", () => Options(0));
        Add("Quit", game.Quit);
        ui.Moons(s, Ui.TopLeft, new Vector2(64f, 880f), 1, 34f, 1);
        ui.Label(s, L.F("{0} of 120 moons", Me.Moons), 26, Ui.TopLeft, new Vector2(108f, 874f), new Vector2(240f, 46f), Ui.Faded);
        ui.Label(s, L.F("{0} silver", Me.silver), 26, Ui.TopRight, new Vector2(-64f, 874f), new Vector2(200f, 46f), Ui.Faded, TextAnchor.MiddleRight);
        ui.Tag(p, Ui.LowRight, new Vector2(-40f, -36f), new Vector2(430f, 46f), 24, TextAnchor.MiddleCenter, false).text = L.T("A game by Christian Xavier Nieto");
        Focus(p, first);
    }

    void Home() => game.Menu();

    Leaf[] Places(Transform s, Func<int, bool> open, Func<int, string> line, Action<int> pick)
    {
        var all = new Leaf[Profile.Places];
        for (int i = 0; i < all.Length; i++)
        {
            int p = i;
            bool can = open(p);
            var b = all[i] = ui.Tile(s, new Vector2(70f + i * 318f, 172f), new Vector2(308f, 216f), () => { if (can) pick(p); });
            ui.Fill(b.transform, Ui.Top, new Vector2(0f, 14f), new Vector2(276f, 104f), can ? Color.white : Ui.Fade(Ui.Ink, 0.2f), can ? Ui.Art("Places/" + game.Catalog.places[p].scene) : null);
            ui.Words(b, game.Catalog.places[p].title, 28, new Vector2(14f, 120f), new Vector2(280f, 42f), Ui.Ink, TextAnchor.MiddleCenter, true);
            ui.Words(b, can ? line(p) : "Not yet", 23, new Vector2(14f, 160f), new Vector2(280f, 34f), Ui.Faded);
            if (p == place) ui.Fill(b.transform, Ui.Low, new Vector2(0f, -11f), new Vector2(180f, 5f), Ui.Ink);
        }
        return all;
    }

    // ---- campaign -----------------------------------------------------------------------------------

    void Campaign()
    {
        for (int p = Profile.Places - 1; p >= 0; p--) if (Me.PlaceOpen(p)) { place = p; break; }
        Stages();
    }

    static int MoonsOf(int p) => Enumerable.Range(p * Profile.Each, Profile.Each).Sum(i => Me.moons[i]);

    static string Picture(Stage s) => s.boss >= 0 ? Catalog.BossIcons[s.boss] : Catalog.MarkIcons[(int)(s.marks.FirstOrDefault(m => m.kind != Kind.Shield && m.kind != Kind.Face) ?? s.marks.First(m => m.kind != Kind.Shield)).kind];

    void Stages()
    {
        var s = Sheet("Places", Home, out var bye);
        Places(s, Me.PlaceOpen, p => L.F("{0} of 24 moons", MoonsOf(p)), p => { place = p; Stages(); });
        var card = game.Catalog.places[place];
        ui.Label(s, card.text, 30, Ui.Top, new Vector2(0f, 396f), new Vector2(1500f, 44f), Ui.Faded, TextAnchor.MiddleCenter, false, true);
        Leaf first = null;
        for (int i = 0; i < Profile.Each; i++)
        {
            int step = place * Profile.Each + i;
            bool open = Me.Open(step);
            var stage = card.Read(place, i);
            var b = ui.Tile(s, new Vector2(70f + i % 4 * 398f, 450f + i / 4 * 246f), new Vector2(386f, 236f), () => { if (open) game.Campaign(step); });
            ui.Icon(b.transform, Picture(stage), Ui.TopLeft, new Vector2(20f, 34f), 150f, !open);
            ui.Words(b, card.stages[i].title, 30, new Vector2(176f, 24f), new Vector2(194f, 74f), Ui.Ink, TextAnchor.MiddleCenter, true);
            if (open)
            {
                ui.Words(b, stage.boss >= 0 ? L.F("{0} arrows", stage.arrows) : L.F("{0} arrows, {1} m", stage.arrows, (int)stage.marks.Max(m => m.z)), 23, new Vector2(176f, 98f), new Vector2(194f, 30f), Ui.Faded);
                ui.Moons(b.transform, Ui.TopLeft, new Vector2(202f, 132f), Me.moons[step], 42f);
                ui.Words(b, Me.best[step] > 0 ? L.F("Best {0}", Me.best[step]) : stage.boss >= 0 ? "A big one" : L.F("{0} for a moon", stage.goals[0]), 23, new Vector2(176f, 180f), new Vector2(194f, 32f), Ui.Faded);
                if (first == null || Me.moons[step] == 0) first = b;
            }
            else ui.Words(b, "Get a moon in the one before", 23, new Vector2(182f, 104f), new Vector2(182f, 90f), Ui.Faded);
        }
        Focus(page, first ? first : bye);
    }

    // ---- the other modes ----------------------------------------------------------------------------

    void Cups()
    {
        place = Mathf.Clamp(place, 0, Profile.Places - 1);
        if (!Me.CupOpen(place)) place = 0;
        var s = Sheet("Cups", Home, out var bye);
        Places(s, Me.CupOpen, p => Me.cups[p] == 0 ? "Not shot yet" : Me.cups[p] == 1 ? "Won" : L.F("Best finish: {0}", Me.cups[p]), p => { place = p; Cups(); });
        ui.Label(s, "Six archers, three arrows each, and the lowest one goes home. The face goes further back every time.", 30, Ui.Top, new Vector2(0f, 398f), new Vector2(1500f, 44f), Ui.Faded, TextAnchor.MiddleCenter, false, true);
        for (int i = 0; i < 5; i++)
        {
            var r = Cup.Rivals[i];
            var c = ui.Fill(s, Ui.TopLeft, new Vector2(70f + i * 318f, 470f), new Vector2(308f, 230f), Ui.Pale).transform;
            ui.Label(c, r.name, 30, Ui.Top, new Vector2(0f, 22f), new Vector2(280f, 46f), Ui.Ink, TextAnchor.MiddleCenter, true);
            ui.Label(c, r.text, 27, Ui.Top, new Vector2(0f, 72f), new Vector2(270f, 78f), Ui.Faded, TextAnchor.MiddleCenter, false, true);
            ui.Moons(c, Ui.Top, new Vector2(0f, 164f), i + 1, 30f, 5);
        }
        Leaf go = null;
        if (Me.CupOpen(place)) go = ui.Button(s, "Shoot the cup", new Vector2(610f, 760f), new Vector2(500f, 92f), () => game.StartCup(place), 38);
        else ui.Label(s, "Beat the big one of a place and its cup opens", 34, Ui.Top, new Vector2(0f, 770f), new Vector2(1000f, 70f), Ui.Ink, TextAnchor.MiddleCenter);
        Focus(page, go ? go : bye);
    }

    void Single(string title, string icon, string text, string best, Action go)
    {
        var s = Sheet(title, Home, out _);
        ui.Icon(s, icon, Ui.TopLeft, new Vector2(170f, 260f), 520f);
        ui.Label(s, text, 38, Ui.TopLeft, new Vector2(800f, 270f), new Vector2(760f, 220f), Ui.Ink, TextAnchor.UpperLeft);
        ui.Label(s, best, 52, Ui.TopLeft, new Vector2(800f, 510f), new Vector2(760f, 80f), Ui.Ink, TextAnchor.MiddleLeft, true);
        Focus(page, ui.Button(s, "Start", new Vector2(800f, 640f), new Vector2(460f, 96f), go, 40));
    }

    void LongWatch() => Single("The Long Watch", "Owl", "One mark at a time and one arrow for each, until you miss three. They get smaller, further and faster, and the wind gets up.", L.F("Best night: {0} marks", Me.watch), game.Watch);

    void Daily()
    {
        var d = Days.Daily(Game.Today);
        Single("Stage of the day", "Balloon", L.F("Ten arrows and ten marks in {0}, the same for everybody. Tomorrow there is another one.", L.T(game.Catalog.places[d.place].title)), L.F("Best today: {0}", Me.dailyDay == Game.Today ? Me.dailyBest : 0), game.Daily);
    }

    // ---- bows and arrows ----------------------------------------------------------------------------

    void Shop(int pick)
    {
        var s = Sheet("Bows and arrows", Home, out _);
        var all = new List<Leaf>();
        for (int i = 0; i < 14; i++)
        {
            int k = i, n = i < 6 ? i : i - 6;
            bool isBow = i < 6, own = isBow ? Me.OwnsBow(n) : Me.OwnsShaft(n), on = isBow ? Me.bow == n : Me.shaft == n;
            string name = isBow ? Bows.All[n].name : Shafts.All[n].name;
            int price = isBow ? Bows.All[n].price : Shafts.All[n].price;
            var at = isBow ? new Vector2(70f + n * 266f, 170f) : new Vector2(70f + n * 199.5f, 480f);
            var size = isBow ? new Vector2(256f, 290f) : new Vector2(190f, 250f);
            var b = ui.Tile(s, at, size, () =>
            {
                if (own) { if (isBow) Me.bow = n; else Me.shaft = n; }
                else if (isBow ? !Me.BuyBow(n) : !Me.BuyShaft(n)) { Sfx.Lose(); return; }
                else { Sfx.Coin(); Feats.Check(Me); }
                Save.Write();
                Shop(k);
            });
            ui.Icon(b.transform, isBow ? Catalog.BowIcons[n] : Catalog.ShaftIcons[n], Ui.Top, new Vector2(0f, 16f), isBow ? 160f : 126f);
            ui.Words(b, name, isBow ? 28 : 24, new Vector2(12f, isBow ? 180f : 146f), new Vector2(size.x - 24f, 40f), Ui.Ink, TextAnchor.MiddleCenter, true);
            ui.Words(b, on ? "With you" : own ? "Take it" : L.F("{0} silver", price), 24, new Vector2(12f, isBow ? 222f : 188f), new Vector2(size.x - 24f, 34f), on ? Ui.Ink : Ui.Faded);
            if (on) ui.Moons(b.transform, Ui.TopRight, new Vector2(-14f, 14f), 1, 28f, 1);
            all.Add(b);
        }
        bool bow = pick < 6;
        int q = bow ? pick : pick - 6;
        var note = ui.Label(s, "", 32, Ui.TopLeft, new Vector2(80f, 760f), new Vector2(1000f, 60f), Ui.Ink, TextAnchor.MiddleLeft, false, true);
        var stats = ui.Box(s, Ui.TopLeft, new Vector2(80f, 826f), new Vector2(1500f, 90f));
        ui.Label(s, L.F("You take {0} of the special arrows to every stage. Q nocks one.", Shafts.Carry), 26, Ui.TopRight, new Vector2(-80f, 764f), new Vector2(560f, 60f), Ui.Faded, TextAnchor.MiddleRight);
        void Tell(int i)
        {
            foreach (Transform c in stats) UnityEngine.Object.Destroy(c.gameObject);
            note.text = L.T(i < 6 ? Bows.All[i].text : Shafts.All[i - 6].text);
            if (i >= 6) return;
            var k = Bows.All[i];
            void Bar(int slot, string name, float v)
            {
                ui.Label(stats, name, 26, Ui.TopLeft, new Vector2(slot * 380f, 10f), new Vector2(120f, 36f), Ui.Ink);
                ui.Fill(stats, Ui.TopLeft, new Vector2(slot * 380f + 124f, 24f), new Vector2(210f, 10f), Ui.Pale);
                ui.Fill(stats, Ui.TopLeft, new Vector2(slot * 380f + 124f, 24f), new Vector2(210f * Mathf.Clamp01(v), 10f), Ui.Ink);
            }
            Bar(0, "Strength", (k.speed - 50f) / 50f);
            Bar(1, "Draw", 1.15f - k.draw * 0.5f);
            Bar(2, "Aim", 1.4f - k.shake * 0.8f);
            Bar(3, "Hold", 0.15f + k.hold * 0.21f);
        }
        Tell(pick);
        ui.Root.gameObject.GetComponent<Ticker>().chosen = g => { int i = all.FindIndex(b => b && b.gameObject == g); if (i >= 0) Tell(i); };
        Focus(page, all[pick]);
    }

    // ---- trophies and options -----------------------------------------------------------------------

    void Trophies()
    {
        var s = Sheet("Trophies", Home, out var bye);
        for (int i = 0; i < Feats.All.Length; i++)
        {
            var f = Feats.All[i];
            bool won = Me.feats.Contains(i);
            var row = ui.Fill(s, Ui.TopLeft, new Vector2(70f + i % 3 * 530f, 172f + i / 3 * 70f), new Vector2(518f, 63f), won ? Ui.Ink : Ui.Pale).transform;
            var c = won ? Ui.Paper : Ui.Ink;
            ui.Moons(row, Ui.TopLeft, new Vector2(12f, 12f), won ? 1 : 0, 40f, 1);
            ui.Label(row, f.Name, 25, Ui.TopLeft, new Vector2(66f, 3f), new Vector2(330f, 32f), c, TextAnchor.MiddleLeft, true);
            ui.Label(row, f.Text, 21, Ui.TopLeft, new Vector2(66f, 33f), new Vector2(440f, 27f), Ui.Fade(c, 0.8f));
            if (!won) ui.Label(row, Mathf.Min(f.Now(Me), f.Goal) + " / " + f.Goal, 21, Ui.TopRight, new Vector2(-12f, 4f), new Vector2(120f, 30f), c, TextAnchor.MiddleRight);
        }
        ui.Label(s, L.F("{0} of 30 trophies.  {1} arrows, {2}% on the mark, {3} bullseyes.", Me.feats.Count, Me.shots, Me.shots == 0 ? 0 : Math.Min(100, 100 * Me.hits / Me.shots), Me.bulls), 28, Ui.Top, new Vector2(0f, 890f), new Vector2(1400f, 46f), Ui.Faded, TextAnchor.MiddleCenter);
        Focus(page, bye);
    }

    void Options(int at)
    {
        bool waiting = Time.timeScale <= 0f;
        var s = Sheet("Options", waiting ? Pause : Home, out _);
        var rows = new List<Leaf>();
        void Row(string name, string value, Action go)
        {
            int i = rows.Count;
            var b = ui.Tile(s, new Vector2(360f, 168f + i * 70f), new Vector2(1000f, 64f), () => { go(); Options(i); });
            ui.Words(b, name, 30, new Vector2(44f, 7f), new Vector2(560f, 50f), Ui.Ink, TextAnchor.MiddleLeft, true);
            ui.Words(b, value, 30, new Vector2(620f, 7f), new Vector2(336f, 50f), Ui.Ink, TextAnchor.MiddleRight);
            rows.Add(b);
        }
        static string Pc(float v) => Mathf.RoundToInt(v * 100f) + "%";
        static float Step(float v) => v > 0.95f ? 0f : Mathf.Round((v + 0.1f) * 10f) / 10f;
        static string On(bool v) => v ? "On" : "Off";
        Row("Music", Pc(Save.Music), () => { Save.Music = Step(Save.Music); Sfx.Levels(); });
        Row("Sound", Pc(Save.Sound), () => { Save.Sound = Step(Save.Sound); Sfx.Levels(); });
        Row("Aim speed", Pc(Save.Speed), () => Save.Speed = Save.Speed > 1.95f ? 0.4f : Mathf.Round((Save.Speed + 0.2f) * 10f) / 10f);
        Row("Turn up and down over", On(Save.Invert), () => Save.Invert = !Save.Invert);
        Row("Follow the arrow", On(Save.Follow), () => Save.Follow = !Save.Follow);
        Row("Gamepad vibration", On(Save.Buzz), () => Save.Buzz = !Save.Buzz);
        Row("Language", L.Spanish ? "Español" : "English", () => { L.Spanish = !L.Spanish; retold = waiting; });
        Row("Full screen", On(Screen.fullScreen), () => Screen.fullScreen = !Screen.fullScreen);
        Row("Follow the screen (VSync)", On(Save.Sync), () => Save.Sync = !Save.Sync);
        if (!waiting) Row("Erase progress", sure ? "Sure?" : "", () => { if (sure) Save.Clear(); sure = !sure; });
        ui.Label(s, "Fonts: Cinzel and Cormorant Garamond (OFL). Trees and rocks: Kenney's Nature Kit (CC0).", 24, Ui.Top, new Vector2(0f, 880f), new Vector2(1400f, 44f), Ui.Faded, TextAnchor.MiddleCenter);
        Focus(waiting ? over : page, rows[at]);
    }

    // ---- shooting -----------------------------------------------------------------------------------

    public void Play()
    {
        if (page) UnityEngine.Object.Destroy(page.gameObject);
        if (over) UnityEngine.Object.Destroy(over.gameObject);
        if (hud) UnityEngine.Object.Destroy(hud.gameObject);
        var r = game.Shoot;
        var st = game.Stage;
        hud = ui.Screen("Hud");
        (back, open) = (null, null);
        score = ui.Tag(hud, Ui.TopLeft, new Vector2(40f, 34f), new Vector2(280f, 72f), 38);
        goal = ui.Tag(hud, Ui.TopLeft, new Vector2(40f, 110f), new Vector2(280f, 46f), 24, TextAnchor.MiddleCenter, false);
        windText = ui.Tag(hud, Ui.Top, new Vector2(0f, 34f), new Vector2(340f, 72f), 32, TextAnchor.MiddleCenter, false);
        windText.rectTransform.anchoredPosition = new Vector2(0f, 6f);
        wind = ui.Box(hud, Ui.Top, new Vector2(0f, 84f), new Vector2(290f, 8f));
        ui.Fill(wind, Ui.Middle, Vector2.zero, new Vector2(290f, 2f), Ui.Fade(Ui.Paper, 0.45f));
        ui.Fill(wind, Ui.Middle, Vector2.zero, new Vector2(8f, 6f), Ui.Paper);
        clock = ui.Tag(hud, Ui.Top, new Vector2(0f, 110f), new Vector2(150f, 56f), 32);
        clock.transform.parent.gameObject.SetActive(st.seconds > 0f || st.mode == Mode.Watch);
        // the quiver, one line for every arrow
        int n = Mathf.Min(18, st.mode == Mode.Watch ? 0 : r.arrows + 4);
        var plate = ui.Fill(hud, Ui.TopRight, new Vector2(-40f, 34f), new Vector2(n * 18f + 40f, 72f), Color.white, Ui.Art("Ui/plaque"), true);
        plate.enabled = n > 0;
        var q = plate.rectTransform;
        quiver = Enumerable.Range(0, n).Select(i => ui.Fill(q, Ui.TopRight, new Vector2(-20f - i * 18f, 10f), new Vector2(15f, 52f), Color.white, Ui.Art("Ui/shaft"))).ToArray();
        arrows = ui.Tag(hud, Ui.TopRight, new Vector2(-40f, 110f), new Vector2(200f, 46f), 24, TextAnchor.MiddleCenter, false);
        special = ui.Tag(hud, Ui.LowRight, new Vector2(-40f, -36f), new Vector2(340f, 56f), 26, TextAnchor.MiddleCenter, false);
        special.transform.parent.gameObject.SetActive(r.specials > 0);
        hearts = st.mode != Mode.Watch ? null : Enumerable.Range(0, 3).Select(i => ui.Fill(hud, Ui.TopRight, new Vector2(-44f - i * 62f, 34f), Vector2.one * 54f, Color.white, Ui.Art("Ui/moon_on"))).ToArray();
        cross = ui.Fill(hud, Ui.Middle, Vector2.zero, Vector2.one * 6f, Ui.Paper);
        ring = Enumerable.Range(0, 4).Select(i => { var b = ui.Fill(hud, Ui.Middle, Vector2.zero, i < 2 ? new Vector2(22f, 4f) : new Vector2(4f, 22f), Ui.Paper); var o = b.gameObject.AddComponent<Outline>(); (o.effectColor, o.effectDistance) = (Ui.Ink, new Vector2(2f, 2f)); return b; }).ToArray();
        say = ui.Tag(hud, Ui.Middle, new Vector2(0f, -250f), new Vector2(620f, 84f), 50);
        sub = ui.Tag(say.transform.parent, Ui.Low, new Vector2(0f, 50f), new Vector2(360f, 50f), 28, TextAnchor.MiddleCenter, false);
        said = 0f;
        bossBar = null;
        if (r.Boss)
        {
            var b = ui.Tag(hud, Ui.Low, new Vector2(0f, -84f), new Vector2(760f, 50f), 30);
            b.text = L.T(Bosses.All[st.boss].name);
            ui.Fill(hud, Ui.Low, new Vector2(0f, -60f), new Vector2(760f, 22f), Ui.Paper);
            ui.Fill(hud, Ui.Low, new Vector2(0f, -63f), new Vector2(754f, 16f), Ui.Ink);
            bossBar = ui.Fill(hud, Ui.Low, new Vector2(0f, -65f), new Vector2(750f, 12f), Ui.Paper);
        }
        string name = st.mode switch { Mode.Campaign => game.Catalog.places[st.place].stages[st.step % Profile.Each].title, Mode.Cup => L.F("Round {0} of {1}", game.Cup.end + 1, Cup.Ends), Mode.Watch => "The Long Watch", _ => "Stage of the day" };
        Say(name);
        sub.transform.parent.gameObject.SetActive(true);
        sub.text = r.Boss ? L.T("Shoot the light before it goes out") : st.mode == Mode.Watch ? L.T("One arrow for each") : L.F("{0} arrows", r.arrows);
        said = 2.2f;
        hint = null;
        if (Me.shots < 25)
        {
            hint = ui.Tag(hud, Ui.Low, new Vector2(0f, r.Boss ? -150f : -40f), new Vector2(1060f, 52f), 28, TextAnchor.MiddleCenter, false);
            hinted = 12f;
        }
        Signs();
        Hud();
    }

    public void Turn() { }

    /// What names a button, written again when somebody changes between the mouse and the gamepad.
    void Signs()
    {
        onPad = Controls.OnPad;
        if (hint) hint.text = L.T(onPad ? "LT: aim    Hold RT: draw    B: let it down    Y: special arrow    Start: pause" : "Right button: aim    Hold the left button: draw    E: let it down    Q: special arrow    Esc: pause");
    }

    /// The sight opens and lights up when the arrow goes in the gold.
    public void Flash() => flash = 1f;

    public void Hud()
    {
        var r = game.Shoot;
        if (r == null || !hud) return;
        if (onPad != Controls.OnPad) Signs();
        var st = game.Stage;
        score.text = st.mode == Mode.Watch ? (r.wavesHit == 1 ? L.T("1 mark") : L.F("{0} marks", r.wavesHit)) : r.score.ToString();
        int s = r.Stars;
        bool line = st.mode == Mode.Campaign && !r.Boss;
        goal.transform.parent.gameObject.SetActive(line);
        if (line) goal.text = s == 3 ? L.T("Three moons") : L.F("Moon {0} at {1}", s + 1, st.goals[s]);
        float w = r.wind;
        windText.text = Mathf.Abs(w) < 0.4f ? L.T("No wind") : (w < 0f ? "‹‹  " : "") + L.F("Wind {0:0.0}", Mathf.Abs(w)) + (w > 0f ? "  ››" : "");
        var bar = (RectTransform)wind.GetChild(1);
        bar.sizeDelta = new Vector2(Mathf.Max(8f, Mathf.Abs(w) * 16f), 6f);
        bar.anchoredPosition = new Vector2(w * 8f, 0f);
        if (clock.transform.parent.gameObject.activeSelf) clock.text = Mathf.CeilToInt(r.clock).ToString();
        for (int i = 0; i < quiver.Length; i++) { quiver[i].enabled = i < r.arrows; quiver[i].color = game.Special && i == 0 ? new Color(1f, 0.85f, 0.45f) : Color.white; }
        arrows.text = st.mode == Mode.Watch ? "" : L.F("{0} arrows", r.arrows);
        arrows.transform.parent.gameObject.SetActive(st.mode != Mode.Watch);
        if (special.transform.parent.gameObject.activeSelf) special.text = (game.Special ? "› " : onPad ? "Y  " : "Q  ") + L.T(Shafts.Of(r.special).name) + "  × " + r.specials;
        if (hearts != null) for (int i = 0; i < 3; i++) hearts[i].sprite = Ui.Art(i < r.hearts ? "Ui/moon_on" : "Ui/moon_off");
        if (bossBar) bossBar.rectTransform.sizeDelta = new Vector2(750f * r.health / r.healthMax, 12f);
        bool see = !game.Watching && r.arrows > 0;
        cross.enabled = see;
        float gap = 16f + game.Spread * 46f + flash * 26f;
        for (int i = 0; i < 4; i++)
        {
            ring[i].enabled = see;
            ring[i].rectTransform.anchoredPosition = i switch { 0 => new Vector2(-gap, 0f), 1 => new Vector2(gap, 0f), 2 => new Vector2(0f, gap), _ => new Vector2(0f, -gap) };
            ring[i].color = Color.Lerp(Ui.Fade(Ui.Paper, game.Charge >= 1f ? 1f : 0.65f), new Color(1f, 0.85f, 0.45f), flash);
        }
    }

    public void Say(string text, int points = 0, int streak = 0)
    {
        say.text = L.T(text);
        said = 1.5f;
        sub.transform.parent.gameObject.SetActive(points > 0);
        if (points > 0) sub.text = "+" + points + (streak > 1 ? "   " + L.F("{0} in a row", streak) : "");
    }

    public void Pause()
    {
        Open("Pause", game.Resume);
        ui.Cover(over, Ui.Fade(Ui.Ink, 0.55f));
        var c = ui.Panel(over, Ui.Middle, Vector2.zero, new Vector2(620f, 656f));
        ui.Label(c, "Paused", 64, Ui.Top, new Vector2(0f, 46f), new Vector2(520f, 84f), Ui.Ink, TextAnchor.MiddleCenter, true);
        ui.Ornament(c, new Vector2(0f, 132f), 380f);
        var first = ui.Button(c, "Resume", new Vector2(70f, 196f), new Vector2(480f, 84f), game.Resume);
        ui.Button(c, "Start again", new Vector2(70f, 292f), new Vector2(480f, 84f), game.Again);
        ui.Button(c, "Options", new Vector2(70f, 388f), new Vector2(480f, 84f), () => Options(0));
        ui.Button(c, "Menu", new Vector2(70f, 484f), new Vector2(480f, 84f), game.Menu);
        Focus(over, first);
    }

    public void Resume()
    {
        if (over) UnityEngine.Object.Destroy(over.gameObject);
        (over, back, open) = (null, null, null);
        PlayerPrefs.Save();
        if (retold) Play();
        retold = false;
    }

    // ---- the end ------------------------------------------------------------------------------------

    RectTransform Close(string title, out RectTransform side)
    {
        if (hud) UnityEngine.Object.Destroy(hud.gameObject);
        hud = null;
        var p = Open("Close", null);
        ui.Cover(p, Ui.Fade(Ui.Ink, 0.45f));
        var c = ui.Panel(p, Ui.Middle, new Vector2(-250f, 0f), new Vector2(1000f, 800f));
        ui.Label(c, title, 70, Ui.Top, new Vector2(0f, 50f), new Vector2(880f, 92f), Ui.Ink, TextAnchor.MiddleCenter, true);
        ui.Ornament(c, new Vector2(0f, 144f));
        side = ui.Panel(p, Ui.Middle, new Vector2(530f, 0f), new Vector2(500f, 800f));
        for (int i = 0; i < Mathf.Min(3, game.Fresh.Count); i++)
        {
            var row = ui.Fill(side, Ui.TopLeft, new Vector2(40f, 560f + i * 70f), new Vector2(420f, 62f), Ui.Ink).transform;
            ui.Moons(row, Ui.TopLeft, new Vector2(12f, 12f), 1, 38f, 1);
            ui.Label(row, Feats.All[game.Fresh[i]].Name, 28, Ui.TopLeft, new Vector2(64f, 6f), new Vector2(340f, 50f), Ui.Paper, TextAnchor.MiddleLeft, true);
        }
        return c;
    }

    public void Results()
    {
        var r = game.Shoot;
        var st = game.Stage;
        int stars = r.Stars;
        string title = r.Boss ? r.won ? "Down it goes" : "It still stands" : st.mode == Mode.Watch ? "The night is over" : st.mode == Mode.Daily ? "Until tomorrow" : stars == 0 ? "Not tonight" : stars == 3 ? "A clean stage" : "Well shot";
        var c = Close(title, out var side);
        float y = 196f;
        if (st.mode == Mode.Campaign)
        {
            // the moons come up one by one
            ui.Moons(c, Ui.Top, new Vector2(0f, y), 0, 120f);
            for (int i = 0; i < stars; i++)
            {
                int k = i;
                var m = ui.Fill(c, Ui.Top, new Vector2((i - 1) * 138f, y), Vector2.one * 120f, Color.white, Ui.Art("Ui/moon_on"));
                m.rectTransform.pivot = Ui.Middle;
                m.rectTransform.anchoredPosition += new Vector2(0f, -60f);
                var rise = m.gameObject.AddComponent<Rise>();
                (rise.after, rise.landed) = (0.45f + i * 0.35f, () => Sfx.Moon(k));
            }
            y += 150f;
        }
        ui.Label(c, st.mode == Mode.Watch ? (r.wavesHit == 1 ? L.T("1 mark") : L.F("{0} marks", r.wavesHit)) : r.score.ToString(), 110, Ui.Top, new Vector2(0f, y), new Vector2(800f, 130f), Ui.Ink, TextAnchor.MiddleCenter, true);
        y += 134f;
        ui.Label(c, game.Record ? "Your best yet" : "", 36, Ui.Top, new Vector2(0f, y), new Vector2(800f, 50f), Ui.Ink, TextAnchor.MiddleCenter, false, true);
        y += 62f;
        ui.Label(c, L.F("{0} arrows    {1} on the mark    {2} bullseyes    best streak {3}", r.shots, r.hits, r.bulls, r.bestStreak), 30, Ui.Top, new Vector2(0f, y), new Vector2(880f, 46f), Ui.Faded, TextAnchor.MiddleCenter);
        y += 54f;
        ui.Label(c, L.F("+{0} silver", game.Paid), 36, Ui.Top, new Vector2(0f, y), new Vector2(800f, 50f), Ui.Ink, TextAnchor.MiddleCenter);
        y += 62f;
        if (st.mode == Mode.Campaign && stars < 3 && !(r.Boss && r.won)) ui.Label(c, r.Boss ? "It takes an arrow every time a light goes out" : L.F("{0} points for the next moon", st.goals[stars]), 30, Ui.Top, new Vector2(0f, y), new Vector2(880f, 46f), Ui.Faded, TextAnchor.MiddleCenter, false, true);
        float b = 60f;
        Leaf first = null;
        Leaf Add(string text, Action go) { var l = ui.Button(side, text, new Vector2(40f, b), new Vector2(420f, 92f), go); b += 106f; first = first ? first : l; return l; }
        if (st.mode == Mode.Campaign && st.step + 1 < Profile.Total && Me.Open(st.step + 1)) Add("Next stage", game.Next);
        Add("Shoot again", game.Again);
        if (st.mode == Mode.Campaign) Add("Places", () => { int p = st.place; game.Menu(); place = p; Stages(); });
        Add("Menu", game.Menu);
        Focus(page, first);
    }

    /// The score board between the rounds of a cup.
    public void Board()
    {
        var cup = game.Cup;
        string title = cup.Out ? "You go home" : cup.Over ? cup.Place == 1 ? "You win the cup" : "The cup is over" : L.F("After round {0}", cup.end);
        var c = Close(title, out var side);
        int row = 0;
        foreach (int i in Enumerable.Range(0, 6).OrderBy(i => cup.home[i] ? 1 : 0).ThenByDescending(i => cup.total[i]))
        {
            bool me = i == 5, home = cup.home[i];
            var bar = ui.Fill(c, Ui.TopLeft, new Vector2(60f, 206f + row * 82f), new Vector2(880f, 74f), me ? Ui.Ink : Ui.Pale).transform;
            var ink = me ? Ui.Paper : home ? Ui.Faded : Ui.Ink;
            ui.Label(bar, home ? "–" : (row + 1).ToString(), 36, Ui.TopLeft, new Vector2(24f, 8f), new Vector2(60f, 58f), ink, TextAnchor.MiddleCenter, true);
            ui.Label(bar, me ? "You" : Cup.Rivals[i].name, 36, Ui.TopLeft, new Vector2(110f, 8f), new Vector2(430f, 58f), ink, TextAnchor.MiddleLeft, true);
            ui.Label(bar, home ? "Home" : "+" + cup.last[i], 32, Ui.TopRight, new Vector2(-170f, 8f), new Vector2(140f, 58f), Ui.Fade(ink, 0.75f), TextAnchor.MiddleRight);
            ui.Label(bar, cup.total[i].ToString(), 38, Ui.TopRight, new Vector2(-28f, 8f), new Vector2(120f, 58f), ink, TextAnchor.MiddleRight, true);
            row++;
        }
        ui.Label(c, L.F("+{0} silver", game.Paid), 34, Ui.Top, new Vector2(0f, 716f), new Vector2(800f, 46f), Ui.Ink, TextAnchor.MiddleCenter);
        Leaf first;
        if (!cup.Over) { first = ui.Button(side, "Next round", new Vector2(40f, 60f), new Vector2(420f, 92f), game.NextEnd); ui.Button(side, "Menu", new Vector2(40f, 166f), new Vector2(420f, 92f), game.Menu); }
        else { first = ui.Button(side, "Shoot again", new Vector2(40f, 60f), new Vector2(420f, 92f), game.Again); ui.Button(side, "Menu", new Vector2(40f, 166f), new Vector2(420f, 92f), game.Menu); }
        Focus(page, first);
    }

#if UNITY_EDITOR
    public void Test(string p)
    {
        switch (p)
        {
            case "title": Title(); break;
            case "cups": Cups(); break;
            case "watch": LongWatch(); break;
            case "daily": Daily(); break;
            case "shop": Shop(0); break;
            case "trophies": Trophies(); break;
            case "options": Options(0); break;
            default: place = int.Parse(p); Stages(); break;
        }
    }
#endif
}
