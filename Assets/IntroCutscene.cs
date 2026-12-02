using System;
using System.Collections;
using UnityEngine;

public class IntroCutscene : MonoBehaviour
{
    public PlayerMovement player;
    public SpriteRenderer actor;    // CutsceneHero
    public float actorSize = 0.3f;
    [Range(0f, 1f)] public float actorX = 0.5f;
    [Range(0f, 1f)] public float actorY = 0.9f;

    [TextArea]
    public string[] lines = {
        "Bir zamanlar...",
        "Bütün şarkılar sustu.",
        "Sadece biri hatırlıyordu."
    };

    public float letterDelay = 0.04f;
    public float fadeTime = 1.5f;
    public bool playOnStart = true;

    string shown = "";
    float alpha = 0f;
    bool playing;

    void Start()
    {
        if (player == null) player = FindFirstObjectByType<PlayerMovement>();
        if (actor != null) actor.enabled = false;

        if (playOnStart)
        {
            alpha = 1f; // oyun hiç görünmeden siyahla başla
            Play();
        }
    }

    // onDone verilirse cutscene bitince ekran siyah kalır ve onDone çağrılır
    public void Play(Action onDone = null, bool fadeInFirst = false, string[] customLines = null)
    {
        if (playing) return;
        StartCoroutine(Run(onDone, fadeInFirst, customLines));
    }

    IEnumerator Run(Action onDone, bool fadeInFirst, string[] customLines)
    {
        string[] script = (customLines != null && customLines.Length > 0) ? customLines : lines;

        playing = true;
        Freeze(true);

        // ekran siyaha dönsün (yıldızdan çağrıldıysa)
        if (fadeInFirst && fadeTime > 0f)
        {
            float t = 0f;
            float from = alpha;
            while (t < fadeTime)
            {
                t += Time.deltaTime;
                alpha = Mathf.Lerp(from, 1f, t / fadeTime);
                yield return null;
            }
        }
        alpha = 1f;

        // yazılar
        foreach (string line in script)
        {
            shown = "";
            yield return null; // aynı Space basışı iki kere sayılmasın

            // harf harf yaz, Space'e basılırsa hepsini göster
            float timer = 0f;
            while (shown.Length < line.Length)
            {
                if (Input.GetKeyDown(KeyCode.Space)) break;
                timer += Time.deltaTime;
                int count = letterDelay > 0f
                    ? Mathf.Min(line.Length, (int)(timer / letterDelay))
                    : line.Length;
                shown = line.Substring(0, count);
                yield return null;
            }
            shown = line;
            yield return null;

            // devam etmek için Space
            while (!Input.GetKeyDown(KeyCode.Space)) yield return null;
        }

        shown = "";

        // yıldızdan çağrıldıysa: ekran siyah kalsın, sahneyi yükle
        if (onDone != null)
        {
            playing = false;
            onDone();
            yield break;
        }

        // giriş cutscene'i: ekran yavaşça açılsın, hero serbest kalsın
        float startAlpha = alpha;
        float fade = 0f;
        while (fade < fadeTime)
        {
            fade += Time.deltaTime;
            alpha = Mathf.Lerp(startAlpha, 0f, fade / fadeTime);
            yield return null;
        }
        alpha = 0f;

        Freeze(false);
        playing = false;
    }

    void Freeze(bool freeze)
    {
        if (player == null) return;
        player.enabled = !freeze;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            if (freeze) rb.linearVelocity = Vector2.zero;
            rb.simulated = !freeze;
        }

        Animator anim = player.GetComponent<Animator>();
        if (freeze && anim != null) anim.SetBool("IsWalking", false);
    }

    void OnGUI()
    {
        float a = Mathf.Clamp01(alpha);
        if (a <= 0f) return;

        GUI.color = new Color(0f, 0f, 0f, a);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);

        GUI.color = Color.white;
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = Screen.height / 20;
        style.alignment = TextAnchor.MiddleCenter;
        style.wordWrap = true;
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(Screen.width * 0.1f, 0, Screen.width * 0.8f, Screen.height * 0.55f), shown, style);

        DrawActor(a);
    }

    void DrawActor(float a)
    {
        if (actor == null || actor.sprite == null) return;

        Sprite s = actor.sprite;
        Texture2D tex = s.texture;
        Rect r = s.textureRect;
        Rect uv = new Rect(r.x / tex.width, r.y / tex.height, r.width / tex.width, r.height / tex.height);

        float h = Screen.height * actorSize;
        float w = h * r.width / r.height;
        float bob = actor.transform.localPosition.y * h / (r.height / s.pixelsPerUnit);

        float x = Screen.width * actorX - w / 2f;
        float y = Screen.height * actorY - h - bob;

        GUI.color = new Color(1f, 1f, 1f, a);
        GUI.DrawTextureWithTexCoords(new Rect(x, y, w, h), tex, uv);
        GUI.color = Color.white;
    }
}