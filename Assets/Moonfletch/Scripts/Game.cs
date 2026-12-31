using System.Collections;
using System.Collections.Generic;
using Moonfletch.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

/// Loads a place, lets the archer shoot a stage on it and tells the screens what happened.
public class Game : MonoBehaviour
{
    enum State { Loading, Menu, Ready, Shooting, Paused, Results }

    const float Wide = 60f, Tight = 22f, Loosest = 1.2f, Surest = 0.08f;

    [SerializeField] Catalog catalog;
    [SerializeField] Camera cam;
    [SerializeField] LineRenderer path;

    public Catalog Catalog => catalog;
    public Shoot Shoot { get; private set; }
    public Stage Stage { get; private set; }
    public Cup Cup { get; private set; }
    public int Paid { get; private set; }
    public bool Record { get; private set; }
    public List<int> Fresh { get; private set; } = new();
    public bool Special { get; private set; }
    public float Charge { get; private set; }
    /// How far the shot can go from where the bow points, in degrees.
    public float Spread { get; private set; } = Loosest;
    public bool Watching => follow != null;
    public static int Today => int.Parse(System.DateTime.Now.ToString("yyyyMMdd"));
    static Bow Mine => (Bow)Save.Me.bow;

    State state = State.Loading;
    Screens ui;
    BowRig bow;
    int bowShown = -1;
    BossView boss;
    readonly List<MarkView> views = new();
    readonly Dictionary<Flight, ArrowView> arrows = new();
    float yaw, pitch, focus, kick, held, shake, followTime, ready;
    bool drawing, aiming;
    Flight follow;
    Vector3 eye;

    void Awake()
    {
        Time.timeScale = 1f;
        Save.Pace();
        eye = new Vector3(0f, Flight.Eye, 0f);
        ui = new Screens(this);
        int p = 0;
        while (p < Profile.Places - 1 && Save.Me.PlaceOpen(p + 1)) p++;
        StartCoroutine(Enter(p, Menu));
    }

    IEnumerator Enter(int place, System.Action then)
    {
        state = State.Loading;
        string scene = catalog.places[place].scene;
        if (!Place.Here || Place.Here.Card != catalog.places[place])
        {
            ui.Curtain(true);
            yield return null;
            if (Place.Here) yield return SceneManager.UnloadSceneAsync(Place.Here.gameObject.scene);
            yield return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Additive);
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(scene));
            ui.Curtain(false);
        }
        then();
    }

    // ---- going around -------------------------------------------------------------------------------

    public void Menu()
    {
        Time.timeScale = 1f;
        Clear();
        Cup = null;
        state = State.Menu;
        Hands(false);
        ui.Title();
        Sfx.Song(catalog.menuSong);
        Sfx.Wind(2f);
    }

    static void Hands(bool on)
    {
        Cursor.visible = !on;
        Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None;
    }

    void Clear()
    {
        foreach (var v in views) if (v) Destroy(v.gameObject);
        foreach (var a in arrows.Values) if (a) Destroy(a.gameObject);
        views.Clear();
        arrows.Clear();
        if (boss) Destroy(boss.gameObject);
        if (bow) bow.gameObject.SetActive(false);
        follow = null;
        path.enabled = false;
        Sfx.Draw(0f);
    }

    public void Campaign(int step) => Begin(catalog.places[step / Profile.Each].Read(step / Profile.Each, step % Profile.Each));
    public void Watch() => Begin(new Stage { mode = Mode.Watch, place = Random.Range(0, Profile.Places), arrows = 1, seed = Random.Range(1, 999999) });
    public void Daily() => Begin(Days.Daily(Today));
    public void StartCup(int place) { Cup = new Cup(place, Random.Range(1, 999999)); Begin(Cup.End()); }
    public void NextEnd() => Begin(Cup.End());
    public void Next() => Campaign(Stage.step + 1);
    public void Again()
    {
        if (Stage.mode == Mode.Watch) Watch();
        else if (Stage.mode == Mode.Daily) Daily();
        else if (Stage.mode == Mode.Cup) StartCup(Cup.place);
        else Campaign(Stage.step);
    }

    void Begin(Stage stage)
    {
        Time.timeScale = 1f;
        Stage = stage;
        StartCoroutine(Enter(stage.place, () =>
        {
            Clear();
            Shoot = new Shoot(stage, Mine, (Shaft)Save.Me.shaft);
            Special = false;
            foreach (var m in Shoot.marks) Raise(m);
            if (Shoot.Boss) boss = Instantiate(catalog.bosses[stage.boss], Place.Here.Den);
            if (bowShown != Save.Me.bow)
            {
                if (bow) Destroy(bow.gameObject);
                bow = Instantiate(catalog.bows[Save.Me.bow], cam.transform);
                bowShown = Save.Me.bow;
            }
            bow.gameObject.SetActive(true);
            yaw = pitch = focus = kick = Charge = 0f;
            drawing = false;
            ready = 1.4f;
            state = State.Ready;
            ui.Play();
            Hands(true);
            Sfx.Song(Shoot.Boss ? catalog.bossSong : Place.Here.Card.song);
            if (Shoot.Boss) Sfx.Roar();
        }));
    }

    void Raise(Mark m)
    {
        var v = Instantiate(catalog.marks[(int)m.kind]);
        v.Show(m, Shoot.time);
        views.Add(v);
    }

    void Pause()
    {
        state = State.Paused;
        Time.timeScale = 0f;
        // the cord goes down: nobody comes back to a bow already drawn
        Let();
        Hands(false);
        Controls.Still();
        ui.Pause();
    }

    /// Nobody loses an arrow because somebody called.
    void OnApplicationFocus(bool on) { if (!on && !Application.isEditor && state is State.Ready or State.Shooting) Pause(); }
    void OnApplicationQuit() { Controls.Still(); Save.Write(); }

    public void Resume()
    {
        Time.timeScale = 1f;
        state = ready > 0f ? State.Ready : State.Shooting;
        Hands(true);
        ui.Resume();
        Sfx.Wind(Shoot.wind);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---- shooting -----------------------------------------------------------------------------------

    void Update()
    {
        Controls.Tick();
        if (Controls.Lost && state is State.Ready or State.Shooting) Pause();
        switch (state)
        {
            case State.Menu:
                float t = Time.time;
                cam.fieldOfView = Wide;
                cam.transform.SetPositionAndRotation(eye + Vector3.up * 0.5f, Quaternion.Euler(-4f + Mathf.Sin(t * 0.13f) * 1.2f, -13f + Mathf.Sin(t * 0.09f) * 4f, 0f));
                if (Controls.Back) ui.Back();
                break;
            case State.Ready:
                Turn();
                if ((ready -= Time.deltaTime) <= 0f) state = State.Shooting;
                if (Controls.Pause) Pause();
                break;
            case State.Shooting:
                Turn();
                Bend();
                Shoot.Tick(Time.deltaTime);
                Show();
                Read();
                ui.Hud();
                if (state == State.Shooting && Controls.Pause) Pause();
                break;
            case State.Paused:
                if (Controls.Back) ui.Back();
                else if (Controls.Pause) Resume();
                break;
        }
    }

    void Turn()
    {
        if (follow == null)
        {
            Controls.Grip = Near() ? 0.5f : 1f;
            Vector2 d = Controls.Look * (Save.Speed * (aiming ? 0.45f : 1f));
#if UNITY_EDITOR
            if (Bot > 0f) d = Vector2.zero;
#endif
            yaw = Mathf.Clamp(yaw + d.x, -70f, 70f);
            pitch = Mathf.Clamp(pitch + (Save.Invert ? -d.y : d.y), -40f, 60f);
        }
        kick = Mathf.MoveTowards(kick, 0f, Time.deltaTime * 9f);
        shake = Mathf.MoveTowards(shake, 0f, Time.deltaTime * 2f);
        float zoom = Mathf.InverseLerp(Loosest, Surest, Spread) * (aiming ? 1f : 0f);
        focus = Mathf.MoveTowards(focus, zoom, Time.deltaTime * 3f);
        var kind = Bows.All[(int)Mine];
        float n = Time.time * 1.4f, hand = aiming ? 0.9f * kind.shake * Mathf.InverseLerp(Surest, Loosest, Spread) : 0f;
        Tremble = new Vector2((Mathf.PerlinNoise(n, 3.1f) - 0.5f) * hand, (Mathf.PerlinNoise(7.7f, n) - 0.5f) * hand) * 2f;
        var look = Quaternion.Euler(-pitch - kick - Tremble.y, yaw + Tremble.x, 0f);
        if (follow != null) { Chase(); return; }
        cam.fieldOfView = Mathf.Lerp(Wide, Tight, focus);
        cam.transform.SetPositionAndRotation(eye + (Vector3)(Random.insideUnitCircle * (shake * 0.06f)), look);
        if (bow) bow.Set(Charge, aiming, Shoot != null && (Shoot.arrows > 0));
    }

    /// There is a mark close to the middle of the view.
    bool Near()
    {
        if (Shoot == null) return false;
        foreach (var m in Shoot.marks)
        {
            if (m.kind == Kind.Shield || !m.Shown(Shoot.time)) continue;
            var p = m.At(Shoot.time);
            var to = new Vector3(p.x, p.y, p.z) - eye;
            if (Vector3.Angle(cam.transform.forward, to) < 1.2f + Mathf.Atan2(m.r * 1.6f, to.magnitude) * Mathf.Rad2Deg) return true;
        }
        return false;
    }

    Vector2 Tremble { get; set; }
    bool eased;

    void Bend()
    {
        var kind = Bows.All[(int)Mine];
        bool can = Shoot.Can && follow == null;
        bool draw = Controls.Draw, look = Controls.Aim;
#if UNITY_EDITOR
        if (Bot > 0f) { Think(can); return; }
#endif
        aiming = look && Shoot.arrows > 0 && follow == null;
        if (!aiming) { held = 0f; Spread = Mathf.MoveTowards(Spread, Loosest, Time.deltaTime * 3.4f); }
        else
        {
            held += Time.deltaTime;
            float best = Surest * kind.shake, steady = kind.draw * kind.hold;
            Spread = held < kind.draw ? Mathf.Lerp(Loosest * kind.shake, best, held / kind.draw) : held < kind.draw + steady ? best : Mathf.Lerp(best, Loosest * kind.shake, (held - kind.draw - steady) / kind.draw);
        }
        if (Controls.Swap && Shoot.specials > 0) { Special = !Special; Sfx.Click(); }
        if (Shoot.specials <= 0) Special = false;
        if (!can) { Let(); return; }
        if (drawing && Controls.Ease) { Let(); eased = true; }
        if (!draw) eased = false;
        if (eased) return;
        if (draw && !drawing) { drawing = true; Charge = 0f; }
        if (!drawing) return;
        if (draw) { Charge = Mathf.Min(1f, Charge + Time.deltaTime / kind.draw); Sfx.Draw(Charge); Guess(); return; }
        // a touch is not a shot
        if (Charge > 0.12f) Loose(yaw + Tremble.x, pitch + Tremble.y, Spread);
        Let();
    }

    void Let() { drawing = false; Charge = 0f; path.enabled = false; Sfx.Draw(0f); }

    void Loose(float y, float p, float error)
    {
        Vector2 off = Random.insideUnitCircle * error;
        Shoot.Loose(y + off.x, p + off.y, Charge, Special);
        bow.Loose(Charge);
        Sfx.Loose();
        Controls.Buzz(0.15f, 0.5f * Charge, 0.1f);
        kick = Mathf.Lerp(0.6f, 1.6f, Charge);
        held = 0f;
        Spread = Loosest;
    }

    /// The whistler shows where it would go.
    void Guess()
    {
        path.enabled = Special && Shoot.special == Shaft.Whistler;
        if (!path.enabled) return;
        var f = Flight.Loose(yaw + Tremble.x, pitch + Tremble.y, Charge, Mine, Shaft.Whistler);
        const int n = 48;
        path.positionCount = n;
        for (int i = 0; i < n; i++)
        {
            for (int k = 0; k < 4 && f.at.y > 0f; k++) f.Tick(Shoot.wind);
            path.SetPosition(i, new Vector3(f.at.x, f.at.y, f.at.z));
        }
    }

    void Show()
    {
        for (int i = views.Count; i < Shoot.marks.Count; i++) Raise(Shoot.marks[i]);
        for (int i = 0; i < views.Count; i++) if (views[i].gameObject.activeSelf || !Shoot.marks[i].down) views[i].Move(Shoot.time);
    }

    /// Goes to the mark to see the arrow come in.
    void Chase()
    {
        followTime += Time.deltaTime;
        var at = new Vector3(follow.at.x, follow.at.y, follow.at.z);
        float z = 0f;
        foreach (var m in Shoot.marks) if (m.Shown(Shoot.time) && (z == 0f || Mathf.Abs(m.At(Shoot.time).x - at.x) < 4f)) z = m.At(Shoot.time).z;
        if (z == 0f) z = 30f;
        var spot = new Vector3(Mathf.Clamp(at.x, -8f, 8f) - 2.6f, 1.9f, z - 6.5f);
        if (followTime < 0.28f) return;
        cam.fieldOfView = 48f;
        cam.transform.position = spot;
        cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation, Quaternion.LookRotation(at - spot), followTime < 0.32f ? 1f : Time.deltaTime * 9f);
        if (bow.gameObject.activeSelf) bow.gameObject.SetActive(false);
        if (follow.done) followTime = Mathf.Max(followTime, 3f);
        if (followTime > 4.1f || followTime > 0.4f && Controls.Skip) { follow = null; bow.gameObject.SetActive(true); }
    }

    bool CanFollow => Save.Follow && Stage.seconds <= 0f && !Shoot.Boss && Stage.mode != Mode.Watch;

    void Read()
    {
        foreach (var n in Shoot.news)
        {
            var at = new Vector3(n.at.x, n.at.y, n.at.z);
            var view = n.mark >= 0 && n.mark < views.Count ? views[n.mark] : null;
            if (n.flight != null && n.what != What.Loosed && arrows.TryGetValue(n.flight, out var a))
            {
                bool stays = view && Shoot.marks[n.mark].Stays;
                if (n.what is What.Miss or What.Blocked || stays || view && Shoot.marks[n.mark].Animal) a.Stick(view ? view.Body : null);
                else a.gameObject.SetActive(false);
            }
            switch (n.what)
            {
                case What.Loosed:
                    var v = Instantiate(catalog.arrow);
                    v.Follow(n.flight);
                    arrows[n.flight] = v;
                    if (CanFollow && follow == null) { follow = n.flight; followTime = 0f; }
                    break;
                case What.Miss: Sfx.Ground(); Fx.Impact(at, Vector3.up, false, 0); ui.Say("Miss"); break;
                case What.Blocked: Sfx.Wood(); view.Hit(); Fx.Impact(at, Vector3.back, true, 0); ui.Say("Blocked"); break;
                case What.Hit:
                    view.Hit();
                    Sfx.Thud(n.ring);
                    if (n.ring >= 9) { Sfx.Bell(n.streak); Controls.Buzz(0.2f, 0.6f, 0.16f); ui.Flash(); }
                    Fx.Impact(at, Vector3.back, true, n.ring);
                    if (Shoot.marks[n.mark].kind != Kind.Weak) ui.Say(n.ring == 10 ? Shoot.marks[n.mark].Animal ? "Heart" : Shoot.marks[n.mark].kind == Kind.Lantern ? "Lantern" : "Bullseye" : L.F("Ring {0}", n.ring), n.points, n.streak);
                    break;
                case What.Burst: Sfx.Burst(); Fx.Burst(at); ui.Say("Burst", n.points, n.streak); break;
                case What.ArrowBack: Sfx.Coin(); Fx.Shine(at); break;
                case What.WeakUp: Sfx.Page(); break;
                case What.WeakGone: Sfx.Roar(); shake = 1f; Controls.Buzz(0.8f, 0.3f, 0.4f); ui.Say("It took one of your arrows"); break;
                case What.BossHit: Sfx.Roar(); Fx.Shine(at, 1.5f); boss.Wince(); shake = 0.7f; break;
                case What.BossDown: Sfx.Won(); Fx.Shine(at, 2.4f); boss.Fall(); shake = 1.6f; Controls.Buzz(1f, 0.6f, 0.7f); ui.Say("Down it goes"); break;
                case What.NewMark: ui.Turn(); break;
                case What.HeartLost: Sfx.Lose(); break;
                case What.Over: StartCoroutine(Over()); break;
            }
        }
        Shoot.news.Clear();
        Sfx.Wind(Shoot.wind);
    }

    IEnumerator Over()
    {
        var mine = Shoot;
        while (follow != null) yield return null;
        yield return new WaitForSeconds(Shoot.Boss ? 1.8f : 0.7f);
        while (state == State.Paused) yield return null;
        // starting again from the pause menu can leave this one waiting
        if (state != State.Shooting || Shoot != mine) yield break;
        state = State.Results;
        Let();
        Hands(false);
        bow.gameObject.SetActive(false);
        var me = Save.Me;
        int old = Stage.mode switch { Mode.Campaign => me.best[Stage.step], Mode.Watch => me.watch, Mode.Daily => me.dailyDay == Stage.seed ? me.dailyBest : 0, _ => int.MaxValue };
        Record = (Stage.mode == Mode.Watch ? Shoot.wavesHit : Shoot.score) > old;
        Paid = me.Book(Shoot);
        if (Stage.mode == Mode.Cup)
        {
            Cup.Close(Shoot.score);
            if (Cup.Over) Paid += me.BookCup(Cup.place, Cup.Place);
        }
        Fresh = Feats.Check(me);
        Save.Write();
        if (Stage.mode == Mode.Cup) ui.Board(); else ui.Results();
        Sfx.Song(catalog.menuSong);
        if (Stage.mode != Mode.Cup && Shoot.won || Stage.mode == Mode.Cup && !Cup.Out) Sfx.Won(); else Sfx.Lose();
    }

#if UNITY_EDITOR
    // ---- only to try things in the editor -----------------------------------------------------------

    /// How clumsy the archer that plays alone is, in degrees. Zero is nobody.
    public float Bot { get; set; }
    float think;
    Mark goal;

    void Think(bool can)
    {
        aiming = goal != null;
        if (!can) { goal = null; Let(); think = 0.5f; return; }
        if ((think -= Time.deltaTime) > 0f) return;
        float draw = Bows.All[(int)Mine].draw;
        if (goal == null)
        {
            foreach (var m in Shoot.marks) if (m.kind != Kind.Shield && m.Shown(Shoot.time) && (goal == null || m.kind == Kind.Weak)) goal = m;
            Charge = 0f;
            return;
        }
        Charge = Mathf.Min(1f, Charge + Time.deltaTime / draw);
        Spread = Mathf.Lerp(Loosest, Surest, Charge);
        Lead(goal, out float y, out float p);
        yaw = Mathf.Lerp(yaw, y, Time.deltaTime * 8f);
        pitch = Mathf.Lerp(pitch, p, Time.deltaTime * 8f);
        if (!goal.Shown(Shoot.time)) { goal = null; Let(); return; }
        if (Charge < 1f || Mathf.Abs(yaw - y) > 0.4f) return;
        Loose(y, p, Bot);
        goal = null;
        Let();
        think = 0.8f;
    }

    void Lead(Mark m, out float y, out float p)
    {
        y = yaw;
        p = pitch;
        float t = Shoot.time + 0.4f;
        for (int i = 0; i < 10; i++)
        {
            P at = m.At(t);
            if (m.Animal) { var h = Beast.Heart(m.kind); at += new P(h.x * m.r * m.Facing(t), h.y * m.r, 0f); }
            if (i == 0) { y = Mathf.Atan2(at.x, at.z) * Mathf.Rad2Deg; p = Mathf.Atan2(at.y - Flight.Eye, at.z) * Mathf.Rad2Deg + 2f; }
            var f = Flight.Loose(y, p, 1f, Mine, Shaft.Field);
            while (f.at.z < at.z && f.age < 5f) f.Tick(Shoot.wind);
            t = Shoot.time + f.age;
            y += Mathf.Atan2(at.x - f.at.x, at.z) * Mathf.Rad2Deg;
            p += Mathf.Atan2(at.y - f.at.y, at.z) * Mathf.Rad2Deg;
        }
    }

    public void TestPage(string page) => ui.Test(page);
    public void TestAll()
    {
        var m = Save.Me;
        for (int i = 0; i < 40; i++) { m.moons[i] = 1 + i * 7 % 3; m.best[i] = 40 + i; }
        for (int i = 0; i < 5; i++) { m.bosses[i] = 1; m.cups[i] = 1 + i; }
        (m.silver, m.bows, m.shafts, m.shaft, m.watch, m.hits, m.shots, m.bulls, m.balloons, m.beasts, m.bestStreak) = (830, 7, 0b1100011, 1, 17, 420, 510, 61, 48, 33, 8);
        Feats.Check(m);
    }
    public void TestBow(int i) { Save.Me.bow = i; Save.Me.shaft = 5; }
    public string TestState() => $"{state} {Stage?.mode} step {Stage?.step} score {Shoot?.score} arrows {Shoot?.arrows} hits {Shoot?.hits}/{Shoot?.shots} time {Shoot?.time:0} health {Shoot?.health} moons {Shoot?.Stars} hearts {Shoot?.hearts} wave {Shoot?.wave} cup {Cup?.end} fps {1f / Time.smoothDeltaTime:0}";
#endif
}
