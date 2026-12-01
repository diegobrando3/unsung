using System.Collections;
using UnityEngine;

public class IntroCutscene : MonoBehaviour
{
    public PlayerMovement player;
    public SpriteRenderer actor;
    public float actorSize = 0.3f;
    [Range(0f, 1f)] public float actorX = 0.5f; // 0 = sol, 1 = sağ
    [Range(0f, 1f)] public float actorY = 0.9f; // 0 = üst, 1 = alt (karakterin ayakları)

    [TextArea]
    public string[] lines = {
        "Bir zamanlar...",
        "Bütün şarkılar sustu.",
        "Sadece biri hatırlıyordu."
    };

    public float letterDelay = 0.04f;
    public float fadeTime = 1.5f;

    string shown = "";
    float alpha = 1f;

    IEnumerator Start()
    {
        if (actor != null) actor.enabled = false; // sahnede görünmesin, sadece animasyonu oynasın
        // cutscene sırasında hero kıpırdamasın
        player.enabled = false;

        foreach (string line in lines)
        {
            shown = "";
            yield return null; // aynı space iki kere olmasın

            // harf harf 
            float t = 0f;
            while (shown.Length < line.Length)
            {
                if (Input.GetKeyDown(KeyCode.Space)) break;
                t += Time.deltaTime;
                int count = Mathf.Min(line.Length, (int)(t / letterDelay));
                shown = line.Substring(0, count);
                yield return null;
            }
            shown = line;
            yield return null;

            // spacele devam
            while (!Input.GetKeyDown(KeyCode.Space)) yield return null;
        }

        // siyah ekran geliyo
        shown = "";
        while (alpha > 0f)
        {
            alpha -= Time.deltaTime / fadeTime;
            yield return null;
        }

        player.enabled = true;
        enabled = false;
    }

    void OnGUI()
    {
        float a = Mathf.Clamp01(alpha);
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