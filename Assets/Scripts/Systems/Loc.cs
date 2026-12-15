using System.Collections.Generic;

public static class Loc
{
    private static readonly Dictionary<string, string[]> Table = new()
    {
        ["tagline"] = new[] { "Read the wind. Loose by moonlight.", "Lee el viento. Dispara bajo la luna." },
        ["play"] = new[] { "Play", "Jugar" },
        ["continue"] = new[] { "Continue", "Continuar" },
        ["stages"] = new[] { "Stages", "Niveles" },
        ["settings"] = new[] { "Settings", "Ajustes" },
        ["credits"] = new[] { "Credits", "Créditos" },
        ["quit"] = new[] { "Quit", "Salir" },
        ["back"] = new[] { "Back", "Volver" },
        ["resume"] = new[] { "Resume", "Continuar" },
        ["restart"] = new[] { "Restart stage", "Reiniciar nivel" },
        ["menu"] = new[] { "Main menu", "Menú principal" },
        ["next"] = new[] { "Next stage", "Siguiente nivel" },
        ["retry"] = new[] { "Retry", "Reintentar" },
        ["paused"] = new[] { "Paused", "Pausa" },
        ["stage_n"] = new[] { "Stage {0}", "Nivel {0}" },
        ["score"] = new[] { "Score: {0}", "Puntos: {0}" },
        ["arrows"] = new[] { "Arrows: {0}", "Flechas: {0}" },
        ["wind"] = new[] { "Wind {0} {1:0.0} m/s", "Viento {0} {1:0.0} m/s" },
        ["wind_calm"] = new[] { "No wind", "Sin viento" },
        ["moving"] = new[] { "Moving target", "Diana en movimiento" },
        ["final_score"] = new[] { "Score {0}", "Puntaje {0}" },
        ["best"] = new[] { "Best {0}", "Récord {0}" },
        ["new_record"] = new[] { "New record!", "¡Nuevo récord!" },
        ["stage_clear"] = new[] { "Stage clear", "Nivel superado" },
        ["try_again"] = new[] { "Not quite", "Casi" },
        ["all_clear"] = new[] { "The last moon falls", "Cae la última luna" },
        ["all_clear_body"] = new[] { "You cleared every stage. Go back for three moons on each.", "Superaste todos los niveles. Vuelve por tres lunas en cada uno." },
        ["need_moon"] = new[] { "Earn at least 1 moon to unlock the next stage.", "Consigue al menos 1 luna para desbloquear el siguiente nivel." },
        ["locked"] = new[] { "Locked", "Bloqueado" },
        ["moons_total"] = new[] { "Moons {0} / {1}", "Lunas {0} / {1}" },
        ["bullseye"] = new[] { "BULLSEYE", "¡AL CENTRO!" },
        ["miss"] = new[] { "Miss", "Fallo" },
        ["streak"] = new[] { "Streak x{0}", "Racha x{0}" },
        ["controls"] = new[] { "Right click: aim   ·   Hold left click: draw   ·   Esc: pause", "Clic derecho: apuntar   ·   Mantén clic izquierdo: tensar   ·   Esc: pausa" },
        ["controls_pad"] = new[] { "LT: aim   ·   Hold RT: draw   ·   Start: pause", "LT: apuntar   ·   Mantén RT: tensar   ·   Start: pausa" },
        ["skip"] = new[] { "Space / click: skip", "Espacio / clic: saltar" },
        ["skip_pad"] = new[] { "A: skip", "A: saltar" },
        ["volume"] = new[] { "Volume", "Volumen" },
        ["sensitivity"] = new[] { "Sensitivity", "Sensibilidad" },
        ["invert_y"] = new[] { "Invert Y axis", "Invertir eje Y" },
        ["killcam"] = new[] { "Arrow cam", "Cámara de flecha" },
        ["fullscreen"] = new[] { "Fullscreen", "Pantalla completa" },
        ["language"] = new[] { "Language", "Idioma" },
        ["language_name"] = new[] { "English", "Español" },
        ["on"] = new[] { "On", "Sí" },
        ["off"] = new[] { "Off", "No" },
        ["credits_body"] = new[]
        {
            "Design, programming and sound\n<b>Christian Xavier Nieto</b>\n\nMade with Unity\n\nThird-party assets are listed in CREDITS.txt",
            "Diseño, programación y sonido\n<b>Christian Xavier Nieto</b>\n\nHecho con Unity\n\nLos recursos de terceros están en CREDITS.txt"
        },
    };

    public static string T(string key)
    {
        return Table.TryGetValue(key, out string[] values) ? values[(int)GameSettings.Language] : key;
    }

    public static string F(string key, params object[] args) => string.Format(T(key), args);
}
